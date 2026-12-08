using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;
using TMPro;
using Newtonsoft.Json;



public class PrisonerGenerator : MonoBehaviour
{
    public TMP_Text resultText;
    public TextAsset characterJson;   // Inspector에서 character.json을 끌어다 넣을 칸
    public TextAsset crimeJson;       // Inspector에서 crime.json을 끌어다 넣을 칸
    public GameObject dotPrefab;
    public Transform dotParent;
    public Image prisonerImage;   // Inspector에서 PrisonerImage를 끌어다 넣을 칸
    public DayManager dayManager;   // Inspector에서 GameManager를 끌어다 넣을 칸

    // character.json의 캐릭터 한 명
    public class CharacterData
    {
        public string name;
        public string job;
        public int danger;
        public int id;
        public string persona;
    }

    // character.json의 그룹 하나 (office, joson, space ...)
    public class CharacterGroup
    {
        public List<CharacterData> character;
    }

    List<CharacterData> characters = new List<CharacterData>();   // 모든 그룹의 캐릭터를 한 목록으로 모음
    List<string>[] crimesByDanger = new List<string>[6];           // crimesByDanger[3] = 위험도 3짜리 범죄 목록 (0번 칸은 안 씀)

    // 범죄 위험도별 형량 범위 (개월). sentenceRange[위험도, 0] = 최소, [위험도, 1] = 최대
    int[,] sentenceRange =
    {
        { 0, 0 },       // 0: 안 씀
        { 1, 24 },      // ★
        { 25, 120 },    // ★★
        { 121, 360 },   // ★★★
        { 361, 720 },   // ★★★★
        { 721, 1000 }   // ★★★★★
    };
    const int maxPrisoners = 15;                       // 교도소 정원
    List<Prisoner> prisoners = new List<Prisoner>();   // 영입된 수감자 목록
    Prisoner candidate;                                // 지금 심사 중인 후보 (없으면 null)
    CharacterData candidateCharacter;                  // 그 후보의 원래 캐릭터 정보 (거절 시 되돌릴 때 필요)
    int nextId = 1;

    void Awake()   // 게임이 시작될 때 한 번 실행
    {
        LoadData();
    }

    void LoadData()
    {
        // character.json → 그룹 이름은 버리고 캐릭터만 전부 모으기
        var groups = JsonConvert.DeserializeObject<Dictionary<string, CharacterGroup>>(characterJson.text);
        foreach (CharacterGroup group in groups.Values)
        {
            characters.AddRange(group.character);
        }

        // crime.json → 별 개수를 위험도 숫자로 바꿔서 저장 ("★★★" → 3)
        var crimes = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(crimeJson.text);
        foreach (var pair in crimes)
        {
            int danger = pair.Key.Length;
            if (danger >= 1 && danger <= 5)
            {
                crimesByDanger[danger] = pair.Value;
            }
        }
    }

    public void GeneratePrisoner()
        {
            if (dayManager.dayDone)
            {
                resultText.text = "오늘은 이미 심사를 마쳤습니다.";
                return;
            }
            if (candidate != null){
                resultText.text += "\n\n아직 심사중 입니다.";
                return;
            }
            if (prisoners.Count >= maxPrisoners){
                resultText.text = $"교도소가 가득 찼습니다.({prisoners.Count}/{maxPrisoners})";
                return;
            }
            if (characters.Count == 0)
            {
                resultText.text = "더이상 범죄자가 없습니다.";
                return;
            }



            Prisoner p = new Prisoner();



            int pick = Random.Range(0, characters.Count);
            CharacterData who = characters[pick];
            characters.RemoveAt(pick);
            p.name = who.name;

            candidate =p;
            candidateCharacter = who;
            ShowImage(who.id);

        // 캐릭터 위험도 이하의 범죄를 전부 후보로 모으기 (danger:4 → 위험도 1~4 범죄)
        List<string> possibleCrimes = new List<string>();
        List<int> possibleDangers = new List<int>();
        for (int d = 1; d <= who.danger; d++)
        {
            if (crimesByDanger[d] == null) continue;   // 그 위험도 범죄가 crime.json에 없으면 건너뜀

            foreach (string crime in crimesByDanger[d])
            {
                possibleCrimes.Add(crime);
                possibleDangers.Add(d);
            }
        }

        // 후보 중 하나 고르기
        int c = Random.Range(0, possibleCrimes.Count);
        p.crime = possibleCrimes[c];
        p.danger = possibleDangers[c];

        // 범죄 위험도에 맞는 범위 안에서 형량 정하기 (1~1000개월)
        p.sentenceMonths = Random.Range(sentenceRange[p.danger, 0], sentenceRange[p.danger, 1] + 1);

        resultText.text =
            $"[심사]\n" +
            $"이름: {p.name}\n" +
            $"죄목: {p.crime}\n" +
            $"위험도: {new string('★', p.danger)}\n" +
            $"형량: {p.sentenceMonths}개월";
    }

    public void AcceptPrisoner()
    {
        if (candidate == null)
        {
            resultText.text = "심사 중인 후보가 없습니다.";
            return;
        }
        if (prisoners.Count >= maxPrisoners)
        {
            resultText.text = "교도소가 가득 차서 영입할 수 없습니다.";
            return;
        }
        
        candidate.id = nextId;
        nextId++;
        prisoners.Add(candidate);
        Instantiate(dotPrefab,dotParent);

        resultText.text = $"수감번호 {candidate.id:D4} {candidate.name} 영입함 \n"+
        $"현재 수감자 : {prisoners.Count}/{maxPrisoners}";

        dayManager.EndDay(candidateCharacter.id);   // ← 비우기 전에 id 넘기기
        prisonerImage.enabled = false;

        candidate = null;
        candidateCharacter = null;
    }

    public void RejectPrisoner()
    {
        if (candidate == null)
        {
            resultText.text = "심사 중인 후보가 없습니다.";
            return;
        }

        characters.Add(candidateCharacter);
        resultText.text = $"{candidate.name} 거절 \n"+
        $"현재 수감자 : {prisoners.Count}/{maxPrisoners}";

        dayManager.EndDay(candidateCharacter.id);   // ← 비우기 전에 id 넘기기
        prisonerImage.enabled = false;

        candidate = null;
        candidateCharacter = null;
    }

    void ShowImage(int id)
    {
        Sprite sprite = Resources.Load<Sprite>("images/" + id);

        if (sprite == null)
        {
            prisonerImage.enabled = false;
            return;
        }

        prisonerImage.sprite = sprite;
        prisonerImage.enabled = true;

    }

}

using UnityEngine;

public class SkinManager : MonoBehaviour
{
    const int COUNT_CHARACTERS = 32;
    public int currentID = 1;

    const int SPRITE_MULTIPLE_FOR_MAIN = 1500;
    public SpriteRenderer sRenderer;
    public int characterSpriteNum = 2;

    public void PreviousCharacter()
    {
        currentID--;
        if (currentID < 1) 
        {
            currentID = COUNT_CHARACTERS;
        }

        ChangeSkin(currentID);
    }

    // Этот метод мы привяжем к кнопке (как в первом ответе)
    public void NextCharacter()
    {
        currentID++; 
        if (currentID > COUNT_CHARACTERS) currentID = 1; // Возвращаемся к первому
        
        ChangeSkin(currentID);
    }

    void ChangeSkin(int id)
    {
        string path = $"Characters/character_{id}/2";
        Sprite newSprite = Resources.Load<Sprite>(path);

        if (newSprite != null)
        {
            sRenderer.sprite = newSprite;

            newSprite.texture.filterMode = FilterMode.Point;
            
            // Если персонаж все еще мелкий, увеличим сам объект в 5 раз
            // (можешь поменять 5 на любое число)
            sRenderer.transform.localScale = new Vector3(SPRITE_MULTIPLE_FOR_MAIN, SPRITE_MULTIPLE_FOR_MAIN, 1f);
        }
        else
        {
            Debug.LogError($"Не нашел файл по пути: {path}");
        }
    }

}

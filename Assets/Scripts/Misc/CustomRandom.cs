using UnityEngine;

public static class CustomRandom
{
    private static int _lastIntRangeValue = 0;
    private static float _lastSingleRangeValue = 0;
    private static int _lastIntRotationValue = 0;
    private static float _lastSingleRotationValue = 0;

    private const int MAX_ATTEMPTS = 100;

    public static int Range(
        int minValue,
        int maxValue,
        ref int lastValue)
    {
        int range = maxValue - minValue;

        // Единственное возможное значение
        if (range <= 1)
        {
            lastValue = minValue;
            return minValue;
        }

        // Предыдущее значение вне диапазона
        if (lastValue < minValue || lastValue >= maxValue)
        {
            lastValue = Random.Range(minValue, maxValue);
            return lastValue;
        }

        // Получаем индекс предыдущего значения
        int lastIndex = lastValue - minValue;

        // Генерируем индекс без предыдущего значения
        int index = Random.Range(0, range - 1);

        // Пропускаем предыдущий индекс
        if (index >= lastIndex)
            index++;

        lastValue = minValue + index;

        return lastValue;
    }

    public static int Range(
        int minValue,
        int maxValue
        )
    {
        return Range(minValue, maxValue, ref _lastIntRangeValue);
    }

    public static float Range(
        float minValue,
        float maxValue,
        ref float lastValue)
    {
        float range = maxValue - minValue;

        // Единственное возможное значение
        if (range <= 0f)
        {
            lastValue = minValue;
            return minValue;
        }

        // Предыдущее значение вне диапазона
        if (lastValue < minValue || lastValue >= maxValue)
        {
            lastValue = Random.Range(minValue, maxValue);
            return lastValue;
        }

        // Получаем индекс предыдущего значения
        float lastIndex = lastValue - minValue;

        // Генерируем индекс без предыдущего значения
        float index = Random.Range(0, range - 1);

        // Пропускаем предыдущий индекс
        if (index >= lastIndex)
            index++;

        lastValue = minValue + index;

        return lastValue;
    }

    public static float Range(
        float minValue,
        float maxValue
        )
    {
        return Range(minValue, maxValue, ref _lastSingleRangeValue);
    }

    public static int Rotation(
        int minValue,
        int maxValue,
        int minDifference,
        ref int lastValue)
    {
        int value;

        for (int i = 0; i < MAX_ATTEMPTS; i++)
        {
            value = Random.Range(minValue, maxValue);

            if (Mathf.Abs(Mathf.DeltaAngle(lastValue, value))
                >= minDifference)
            {
                lastValue = value;
                return value;
            }
        }

        lastValue = Random.Range(minValue, maxValue);
        return lastValue;
    }

    public static int Rotation(
        int minValue,
        int maxValue,
        int minDifference)
    {
        return Rotation(
            minValue,
            maxValue,
            minDifference,
            ref _lastIntRotationValue
        );
    }

    public static float Rotation(
        float minValue,
        float maxValue,
        float minDifference,
        ref float lastValue)
    {
        float value;

        for (int i = 0; i < MAX_ATTEMPTS; i++)
        {
            value = Random.Range(minValue, maxValue);

            if (Mathf.Abs(Mathf.DeltaAngle(lastValue, value))
                >= minDifference)
            {
                lastValue = value;
                return value;
            }
        }

        lastValue = Random.Range(minValue, maxValue);
        return lastValue;
    }

    public static float Rotation(
        float minValue,
        float maxValue,
        float minDifference)
    {
        return Rotation(
            minValue,
            maxValue,
            minDifference,
            ref _lastSingleRotationValue
        );
    }
}

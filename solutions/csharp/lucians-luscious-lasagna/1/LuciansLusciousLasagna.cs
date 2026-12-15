class Lasagna
{
    private int lasagnaExpectedCookingTime = 40;
    private int lasagnaPrepTimePerLayer = 2;


    public int ExpectedMinutesInOven() => lasagnaExpectedCookingTime;

    public int RemainingMinutesInOven(int timePassed) => ExpectedMinutesInOven() - timePassed;

    public int PreparationTimeInMinutes(int Layers) => Layers * lasagnaPrepTimePerLayer;

    public int ElapsedTimeInMinutes(int lasagnaLayers, int timePassed) => PreparationTimeInMinutes(lasagnaLayers) + timePassed;

}

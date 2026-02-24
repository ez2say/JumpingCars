public interface ICarSpawner
{
    void RegisterCar(CarView car);
    void UnregisterCar(CarView car);
    void UpdateSpeedBasedOnRoadIndex(int roadIndex);
    void ResetCars();
    void Tick();
}
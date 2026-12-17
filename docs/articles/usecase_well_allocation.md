# Well allocation

The aim of well allocation is to determine the flow rates of individual wells when this is not measured or trusted. 

Usually the total flow from all wells is measured for each phase after topside separation, while at best only 
some of the individual wells have measured flow rates with multi-phase meters. 
Usually one or more non-flow rate measurements are available for each well, such as wellhead pressure and temperature, 
production choke opening, gas-lift rate, as well as possibly the pressures and temperature either side of the 
production choke, or bottom-hole measurements.  

Part of the challenge of well allocation is that measurements at the well are not possible to calibrate and 
so are subject to drifting that result in biased measurements, and bottom-hole measurements often have reliability issues. 
Even topside flow measurements can be biases, especially for water and gas phases, and even multiphase meters 
are often not completely reliable unless they have been calibrated and maintained. 

Another challenge is that the near-well dynamics in the reservoir can cause wells characteristics to change 
over time and depending if the well is produced in excess of how rapidly the near-well area can be replenished, the 
changes can be either slow or rapid. This comes in addition to the gradual pressure reduction in the reservoir over time 
as the reservoir is depleted, and volumes and height of gas caps and oil zones change. 

The traditional approach to well allocation is steady-state regression based methods, but dynamic identification 
methods have several advantages that can improve identification accuracy and capture more of the information in the dataset
- there are significant lag times between well and topside measurements, traditional regression may fail to capture cause and effect relationships
- well startups are often done as rapidly as possible, and wells may not ever be in a steady-state until several hours after chokes and gas-lift rates have reach their desired values, yet these periods are often the most informative in terms of determining individual well contributions to the totals

Below is a synthetic example of well allocation for an idealized case of just 3 wells:

[!code-csharp[Examples](../../TimeSeriesAnalysis.Tests/Examples/WellAllocation.cs?name=ex_WELL_ALLOCATION)]

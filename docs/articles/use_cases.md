# Use-cases

Actual use can be diverse and limited by our imagination, and it is therefore not possible to give a complete list. 

## General use-cases

Some of the already identified use-cases include:
- **feedback loop analysis** (disturbance-driven modeling : disturbance signal is estimated and drives simulations)
	- single-loop identification, simulation and control design
	- multi-loop simulation and control design (propagation of disturbances across multiple loops, "propagation models" )
- **condition monitoring**, 
	- modeling relationships between process variables and monitoring change in these variables over time, for instance to detect equipment degradation or fouling
- **optimization models**
	- identification of dynamic models for use in empirical MPC (model-based predictive control) **(1)**
	- identification of models for use in dynamic or static RTO (real-time-optimization) **(2)**
- **extending or improving physics-based simulators**
	- proxy-models (identified rapidly solved stand-ins for complex physics based models, for instance for optimization)	
	- hybrid modeling (combining physical and empirical modeling)
		- quasi-dynamic physical models (steady-state is physics-based, dynamic behavior is empirical)**(3)**
		- combined physical and empirical models (for example physical model for process equipment and empirical model for flow line and wells)
> [!Note]
> **(1)** An identified UnitModel is very similar to the step-models used empirical MPC, and can be converted and exported directly for use in empirical MPC.

> [!Note]
> **(2)** Even if RTO is usually a steady-state optimization, it can be beneficial to fit dynamic models to the process to capture as much of the
> information from changes in the data set as possible. For optimization, the steady-state of dynamic model can be used (as is directly outputted by for instance *UnitModel*). 
> Fitting dynamic models avoids the traditional challenges related to selecting steady-state periods for RTO.

> [!Note]
> **(3)** Given a steady-state simulator $y_{ss} = f_{ss}(u)$. 
> This can be extended to a quasi-dynamic model 
>
> $y_{dyn} = f_{dyn}(f_{ss}(u), \theta_{dyn})$ 


## Oil and gas specific use-cases

- **well allocation** : continuously estimating flow rates for individual wells when not all well rates are measured or trusted
- **well optimization** : optimizing well setpoints to maximize production while obeying constraints on topside processing
- **well startup modeling** : estimating steady-state well "curves" from transient data from rapid well start-ups  
- **multi-field optimization** : modeling and optimizing jointly multiple fields with shared infrastructure (like joint export pipelines and to common process facilities)

> [!Note]
> For *well allocation* and *well optimization* the transport delays can be **on the order of 30 minutes**, so fitting models of the relationship
> between well and topside requires accounting for transport delays.
> For *multi-field optimization* for instance when multiple field produce to the same pipeline that delivers to a common processing facility, the transport delays can often be on the
> order of many hours, **20 hours or more** is not unheard of. 


> [!Note]
> Physics-based simulators such as NeqSim are often used to describe topside processing. These kind of simulators are 
> usually *steady-state*. Often there is a desire for a combined/joined well and topside model either for allocation or optimization,
> and this library is a way to extend these kind of simulators into a hybrid steady-state/dynamic modeling framework.  










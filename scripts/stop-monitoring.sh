#!/usr/bin/bash
kubectl delete -f monitoring/grafana/
kubectl delete -f monitoring/kube-state-metrics/
kubectl delete -f monitoring/service.yaml
kubectl delete -f monitoring/prometheus-deployment.yaml
kubectl delete -f monitoring/configmap.yaml
kubectl delete -f monitoring/clusterRole.yaml
kubectl delete -f namespaces/monitoring.yaml



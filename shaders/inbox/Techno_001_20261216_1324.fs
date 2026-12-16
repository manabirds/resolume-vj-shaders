/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "monolithDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.5 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "metallicRoughness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "accentRed", "TYPE": "color", "DEFAULT": [1.0, 0.08, 0.15, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopTime = mod(TIME * speed, 8.0) * 0.785398163;
  vec2 tCirc = vec2(cos(loopTime), sin(loopTime));
  
  float kick = (audioBass > 0.001) ? audioBass : pow(0.5 + 0.5 * cos(phase * 6.2831853), 5.0);
  vec2 p = uv * (3.5 * monolithDensity);
  float colGate = sin(p.x * 2.0 + tCirc.x * 1.5);
  float rowGate = cos(p.y * 3.0 + tCirc.y * 1.5);
  float structDist = max(abs(fract(p.x) - 0.5), abs(fract(p.y) - 0.5));
  
  vec3 normal = normalize(vec3(dFdx(structDist) * 15.0, dFdy(structDist) * 15.0, 0.5));
  vec3 lightPos = vec3(tCirc.x * 1.5, tCirc.y * 1.5, 1.0);
  float diff = max(dot(normal, normalize(lightPos)), 0.0);
  float spec = pow(max(dot(reflect(-vec3(0,0,1), normal), normalize(lightPos)), 0.0), 12.0) * metallicRoughness;
  
  float wire = smoothstep(0.46, 0.49, structDist);
  float redSeam = smoothstep(0.48, 0.495, structDist) * (0.8 + kick * 1.5);
  
  vec3 metal = vec3(0.08, 0.09, 0.11) + vec3(0.4, 0.42, 0.45) * (diff * 0.7 + spec);
  vec3 laser = hsv2rgb(vec3(fract(0.02 + hueShift), 0.95, 1.0)) * accentRed.rgb;
  
  vec3 col = mix(metal, laser, redSeam * laserGlow) + wire * vec3(0.15);
  col *= (1.0 - length(uv) * 0.55);
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

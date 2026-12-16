/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Heavy Brutalist Industrial Gates with Metallic Specular Lighting",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gateCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "metalRoughness", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "laserGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [1.0, 0.1, 0.0, 1.0] }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float boxSDF(vec2 p, vec2 b) {
  vec2 d = abs(p) - b;
  return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float tau = 6.2831853;
  float loopT = mod(TIME * speed, 8.0) / 8.0 * tau;
  float beat = pow(0.5 + 0.5 * cos(phase * tau), 8.0);
  
  vec3 lightPos = vec3(cos(loopT), sin(loopT), 1.5);
  vec3 col = vec3(0.02);
  
  vec2 gridUV = uv;
  gridUV.x = abs(gridUV.x) - 0.4 - beat * 0.1;
  
  float dBox = boxSDF(gridUV, vec2(0.2, 0.8));
  vec2 norm = vec2(dBox - boxSDF(gridUV - vec2(0.01, 0.0), vec2(0.2, 0.8)),
                   dBox - boxSDF(gridUV - vec2(0.0, 0.01), vec2(0.2, 0.8)));
  norm = normalize(norm);
  
  vec3 surfPos = vec3(uv, 0.0);
  vec3 lightDir = normalize(lightPos - surfPos);
  float diff = max(0.0, dot(vec3(norm, 0.5), lightDir));
  float spec = pow(diff, 32.0 / metalRoughness);
  
  if (dBox < 0.0) {
    col = vec3(0.15) * diff + vec3(0.8) * spec;
  }
  
  float laser = smoothstep(0.01, 0.0, abs(uv.y - sin(uv.x * 10.0 + loopT) * 0.1));
  vec3 lCol = hsv2rgb(vec3(fract(hueShift), 0.9, 1.0)) * accentColor.rgb;
  col += laser * lCol * (2.0 + audioBass * 3.0);
  
  float rim = 0.01 / (abs(dBox) + 0.005);
  col += lCol * rim * laserGlow;
  
  gl_FragColor = vec4(col, 1.0);
}

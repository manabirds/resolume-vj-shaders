/*{
  "ISFVSN": "2.0",
  "TARGET": "FF_SOURCE",
  "DESCRIPTION": "Tightly wound logarithmic plasma filaments swirl rapidly down a glowing coaxial vortex funnel that fills the entire frame with layered helical depth.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uArms",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 2.0,
      "MAX": 8.0
    },
    {
      "NAME": "uSpiral",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 1.3,
      "MIN": 0.4,
      "MAX": 2.8
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float r = max(length(uv), 0.001);
  float theta = atan(uv.y, uv.x);
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  float logR = log(r) * uSpiral - t;
  float spiralCoord = logR - theta * uArms;
  
  float n1 = sin(spiralCoord) * cos(theta * 2.0 + t);
  float n2 = sin(spiralCoord * 2.0 - t * 2.0);
  float plasma = pow(1.0 - abs(n1 * n2), 2.5);
  
  vec3 col = vec3(0.05, 0.3, 0.8) * plasma * uGlow;
  col += vec3(0.8, 0.2, 0.9) * pow(plasma, 3.0);
  col += vec3(1.0, 0.8, 0.3) * smoothstep(0.4, 0.0, r) * (1.0 + audioBoost * 2.0);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}

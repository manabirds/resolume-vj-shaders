/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Liquid mercury slime spreads across the entire frame, reflecting distorted environment highlights and glowing iridescent Fresnel edges.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uRoughness",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uAudioLow",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "uHueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec3 acesApprox(vec3 x) {
  return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 tCircle = vec2(cos(t), sin(t));

  vec2 p = uv * uScale + tCircle * 0.5;
  float h = sin(p.x) * cos(p.y) + sin(p.x * 2.0 - t) * 0.5;
  
  float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
  
  vec2 normal = vec2(cos(p.x), sin(p.y)) * (1.0 + audioBoost);
  vec3 reflDir = reflect(vec3(uv, -1.0), normalize(vec3(normal, 1.0)));
  
  vec3 col = vec3(0.1, 0.15, 0.2) + 0.8 * abs(reflDir);
  float fresnel = pow(1.0 - abs(dot(normalize(vec3(uv, 1.0)), vec3(0.0, 0.0, 1.0))), 3.0);
  
  vec3 iridescence = 0.5 + 0.5 * cos(6.2831853 * (fresnel * vec3(1.0, 1.2, 1.5) + uHueShift));
  col += iridescence * fresnel * (1.5 + audioBoost * 2.0);
  
  col = acesApprox(col);
  gl_FragColor = vec4(col, 1.0);
}

/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "A dynamic thermography heat-map and isotherm contour lines ripple across the full frame with intense temperature fields.",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {"NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0},
    {"NAME": "uScale", "TYPE": "float", "DEFAULT": 2.4, "MIN": 0.8, "MAX": 6.0},
    {"NAME": "uContourBoost", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5},
    {"NAME": "uHeatBias", "TYPE": "float", "DEFAULT": 0.0, "MIN": -0.4, "MAX": 0.4},
    {"NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0}
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
  float kick = shapeAudio(uAudioLow);
  
  vec2 p = uv;
  float n = 0.0;
  float amp = 1.0;
  float freq = 1.0;
  
  for(int i = 0; i < 4; i++) {
    p += vec2(sin(t * 0.5 + p.y), cos(t * 0.3 - p.x)) * 0.2;
    n += sin(p.x * freq + t) * cos(p.y * freq - t) * amp;
    freq *= 2.0;
    amp *= 0.5;
  }
  
  float temp = clamp(0.5 + 0.5 * n + uHeatBias + kick * 0.3, 0.0, 1.0);
  float contour = abs(sin(temp * 25.0)) * uContourBoost;
  
  vec3 col = vec3(0.0);
  if (temp < 0.25) {
    col = mix(vec3(0.0, 0.0, 0.5), vec3(0.0, 0.5, 1.0), temp * 4.0);
  } else if (temp < 0.5) {
    col = mix(vec3(0.0, 0.5, 1.0), vec3(0.8, 0.0, 0.8), (temp - 0.25) * 4.0);
  } else if (temp < 0.75) {
    col = mix(vec3(0.8, 0.0, 0.8), vec3(1.0, 0.5, 0.0), (temp - 0.5) * 4.0);
  } else {
    col = mix(vec3(1.0, 0.5, 0.0), vec3(1.0, 1.0, 1.0), (temp - 0.75) * 4.0);
  }
  
  col += vec3(contour);
  gl_FragColor = vec4(col, 1.0);
}

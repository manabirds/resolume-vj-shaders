/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "An obsidian-glass surface carved with 5-fold aperiodic Penrose tiles reveals glowing golden-ratio ridges and cyan-tinted structural vertices. [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 6.5, "MIN": 3.0, "MAX": 14.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uGoldMix", "TYPE": "float", "DEFAULT": 0.55, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
  float loopProgress = mod(TIME * speed * 0.1, 1.0);
  float t = loopProgress * 2.0 * PI;
  
  uv *= uScale;
  
  float s = 0.0;
  float ridgeMin = 10.0;
  for(int i = 0; i < 5; i++) {
    float ang = float(i) * 1.25663706 + 0.08 * sin(t * 0.25);
    float w = cos(dot(uv, vec2(cos(ang), sin(ang))) * 3.14159265 + t * 0.6);
    s += w;
    ridgeMin = min(ridgeMin, abs(w));
  }
  
  float pattern = smoothstep(0.1, 0.0, ridgeMin);
  vec3 goldCol = vec3(0.96, 0.77, 0.41);
  vec3 cyanCol = vec3(0.02, 0.71, 0.83);
  vec3 col = mix(cyanCol, goldCol, uGoldMix) * pattern * uGlow;
  
  gl_FragColor = vec4(col, 1.0);
}

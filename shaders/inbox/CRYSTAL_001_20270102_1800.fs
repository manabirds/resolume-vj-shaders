/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Sharp faceted crystal refraction and prismatic diamond sparkles fill the screen with geometric light scattering.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.5, "MAX": 10.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.04, "MIN": 0.0, "MAX": 0.15 },
    { "NAME": "uSparkle", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
  vec2 gv = fract(uv) - 0.5;
  float d = length(gv);
  
  float facet = sin(gv.x * 10.0 + t) * cos(gv.y * 10.0 - t);
  float glint = pow(clamp(facet, 0.0, 1.0), 4.0) * uSparkle;
  
  vec3 col = vec3(0.1, 0.4, 0.9) * glint + vec3(0.8, 0.9, 1.0) * pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
  gl_FragColor = vec4(col, 1.0);
}

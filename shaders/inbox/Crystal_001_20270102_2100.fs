/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Sharp polygonal crystal facets refract white light into chromatic dispersion rays and glittering specular points.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.8, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= uScale;
  
  float t = TIME * uSpeed * 0.2;
  vec2 gv = fract(uv * 3.0) - 0.5;
  vec2 id = floor(uv * 3.0);
  
  float n = hash(id);
  float dist = length(gv + (n - 0.5) * 0.5);
  
  vec3 col = vec3(0.0);
  col.r += smoothstep(0.4, 0.0, dist + sin(t + n * 6.28) * uDispersion * 0.1);
  col.g += smoothstep(0.4, 0.0, dist);
  col.b += smoothstep(0.4, 0.0, dist - cos(t + n * 6.28) * uDispersion * 0.1);
  
  col *= uGlow * (1.0 + pow(clamp(uAudioLow, 0.0, 1.0), 2.5));
  col = col / (1.0 + col);
  
  gl_FragColor = vec4(col, 1.0);
}

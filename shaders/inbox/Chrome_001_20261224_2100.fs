/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Futuristic Y2K Liquid Chrome & Mercury Slime VJ visual with iridescent rainbow sheen.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uWarp", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }
  ]
}*/
float noise(vec2 p) {
  return sin(p.x * 12.9898 + p.y * 78.233) * 43758.5453;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;
  
  vec2 p = uv * uScale;
  p += vec2(sin(t + p.y), cos(t - p.x)) * uWarp;
  
  float n = sin(p.x + sin(p.y)) * 0.5 + 0.5;
  vec3 normal = normalize(vec3(cos(p.x), sin(p.y), 1.0));
  vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
  
  float diff = max(dot(normal, lightDir), 0.0);
  vec3 sheen = vec3(sin(n * 6.28 + t), sin(n * 6.28 + t + 2.0), sin(n * 6.28 + t + 4.0)) * 0.5 + 0.5;
  
  vec3 col = mix(vec3(0.05), sheen, diff * uGlow);
  gl_FragColor = vec4(col, 1.0);
}

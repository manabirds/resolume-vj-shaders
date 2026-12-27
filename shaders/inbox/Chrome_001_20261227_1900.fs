/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "A futuristic Y2K liquid mercury blob flows continuously across the frame, reflecting distorted environment gradients with razor-sharp fresnel rim highlights. [Layer4 / Main Visual]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 3.5, "MIN": 1.0, "MAX": 8.0 },
    { "NAME": "uRoughness", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
const float PI = 3.14159265359;

float noise(vec2 p) {
  return sin(p.x + sin(p.y)) * cos(p.y - cos(p.x));
}

float heightMap(vec2 p, float t) {
  return noise(p * 2.0 + t) * 0.5 + noise(p * 4.0 - t * 1.5) * 0.25;
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.xy.x, RENDERSIZE.xy.y);
  float loopProgress = mod(TIME * speed * 0.12, 1.0);
  float t = loopProgress * 2.0 * PI;
  
  uv *= uScale;
  
  float eps = 0.01;
  float h = heightMap(uv, t);
  float hx = heightMap(uv + vec2(eps, 0.0), t);
  float hy = heightMap(uv + vec2(0.0, eps), t);
  
  vec3 normal = normalize(vec2(h - hx, h - hy).xyx * vec3(1.0, 1.0, uRoughness) + vec3(0.0, 0.0, 1.0));
  vec3 viewDir = vec3(0.0, 0.0, 1.0);
  float fresnel = pow(1.0 - max(dot(normal, viewDir), 0.0), 3.0);
  
  vec3 refCol = 0.5 + 0.5 * cos(2.0 * PI * (vec3(0.2, 0.6, 0.9) * (normal.xyx + hueShift) + vec3(0.0, 0.33, 0.67)));
  vec3 col = mix(refCol, vec3(1.0), fresnel);
  
  gl_FragColor = vec4(col, 1.0);
}

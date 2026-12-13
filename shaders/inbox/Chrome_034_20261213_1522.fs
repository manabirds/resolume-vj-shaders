/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "liquidDensity",
      "TYPE": "float",
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.1,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 p = uv * liquidDensity;
  float n = sin(p.x + tCircle.x) * cos(p.y + tCircle.y);
  n += sin(p.x * 2.0 - tCircle.y) * 0.5;
  
  vec3 normal = normalize(vec3(cos(n), sin(n), 0.5));
  vec3 lightDir = normalize(vec3(tCircle, 1.0));
  float diff = max(dot(normal, lightDir), 0.0);
  
  vec3 chrome = vec3(0.7, 0.75, 0.8) * diff;
  chrome += vec3(0.3, 0.6, 1.0) * pow(1.0 - abs(normal.z), 2.0);
  chrome *= glowIntensity;
  
  gl_FragColor = vec4(clamp(chrome, 0.0, 1.0), 1.0);
}

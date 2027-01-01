/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "An iridescent Y2K mercury slime texture ripples across the entire view, producing sharp specular highlights and rainbow dispersion.",
  "INPUTS": [
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 3.5,
      "MIN": 1.0,
      "MAX": 7.0
    },
    {
      "NAME": "uRoughness",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.2,
      "MAX": 3.0
    },
    {
      "NAME": "uIridescence",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    }
  ]
}*/
float noise(vec2 p) {
  return sin(p.x * 10.0) * cos(p.y * 10.0);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
  float t = loopProgress * 6.2831853;

  vec2 p = uv * uScale;
  vec2 q = vec2(0.0);
  q.x = sin(p.x + t * 0.5) + cos(p.y - t * 0.3);
  q.y = cos(p.x - t * 0.4) + sin(p.y + t * 0.6);

  vec2 r2 = vec2(0.0);
  r2.x = sin(p.x + q.x * uRoughness + t * 0.2);
  r2.y = cos(p.y + q.y * uRoughness - t * 0.2);

  float h = sin(r2.x * 4.0) * cos(r2.y * 4.0);
  vec2 grad = vec2(cos(r2.x * 4.0) * 4.0, -sin(r2.y * 4.0) * 4.0);
  vec3 N = normalize(vec3(grad * 0.2, 1.0));

  vec3 lightDir = normalize(vec3(sin(t), cos(t), 1.0));
  float spec = pow(max(dot(reflect(-lightDir, N), vec3(0.0, 0.0, -1.0)), 0.0), 16.0);
  
  vec3 baseChrome = vec3(0.7, 0.75, 0.8) + spec * 1.5;
  vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (h * uIridescence + vec3(0.0, 0.3, 0.6)));
  vec3 col = mix(baseChrome, rainbow, 0.45);

  gl_FragColor = vec4(col, 1.0);
}

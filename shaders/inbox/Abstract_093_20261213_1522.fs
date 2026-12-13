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
      "NAME": "scale",
      "TYPE": "float",
      "DEFAULT": 2.5,
      "MIN": 0.5,
      "MAX": 6.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "primaryColor",
      "TYPE": "color",
      "DEFAULT": [0.0, 0.8, 1.0, 1.0]
    }
  ]
}*/
void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  vec2 tCircle = vec2(cos(t), sin(t));
  
  vec2 p = uv * scale;
  float r = length(p);
  float a = atan(p.y, p.x);
  
  for(int i = 1; i < 4; i++) {
    float fi = float(i);
    a += sin(r * fi - tCircle.x * fi) * 0.5;
    p += vec2(cos(a - tCircle.y), sin(a + tCircle.x)) / fi;
  }
  
  float wave = sin(p.x + p.y + tCircle.x * 3.0);
  float plasma = sin(r * 3.0 - tCircle.y * 4.0 + wave);
  
  vec3 col = primaryColor.rgb * (0.5 + 0.5 * sin(plasma * 3.14159 + hueShift * 6.2831853));
  col += vec3(0.8, 0.1, 0.7) * abs(sin(a * 2.0 + t));
  col *= (1.0 - 0.3 * r);
  col *= glowIntensity;
  
  gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}

/*{
  "ISFVSN": "2.0",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 5.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.5
    }
  ]
}*/

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = TIME * speed * 0.5;
  
  float r = length(uv);
  float theta = atan(uv.y, uv.x);
  
  theta += twist * sin(r * 3.0 - t);
  
  vec2 p = vec2(r * cos(theta), r * sin(theta));
  
  vec3 col = vec3(0.0);
  for (float i = 1.0; i < 5.0; i++) {
    p += vec2(cos(p.y * complexity + t + i), sin(p.x * complexity - t - i)) * 0.4;
    vec2 q = p * complexity + vec2(t * 0.2);
    float wave = sin(q.x) + cos(q.y);
    vec3 layerColor = 0.5 + 0.5 * cos(6.318 * (hueShift + i * 0.25 + vec3(0.0, 0.33, 0.67) + wave * 0.2));
    col += layerColor / (abs(wave) + 0.5);
  }
  
  col *= 0.3 * glowIntensity;
  col = mix(col, vec3(0.02, 0.01, 0.05), smoothstep(0.0, 1.5, r));
  col = clamp(col, 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}
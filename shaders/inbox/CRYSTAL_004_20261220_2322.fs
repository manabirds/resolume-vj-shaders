/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uSpeed",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 2.5
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.5,
      "MAX": 10.0
    },
    {
      "NAME": "uDispersion",
      "TYPE": "float",
      "DEFAULT": 0.04,
      "MIN": 0.0,
      "MAX": 0.15
    },
    {
      "NAME": "uSparkle",
      "TYPE": "float",
      "DEFAULT": 1.4,
      "MIN": 0.3,
      "MAX": 3.0
    },
    {
      "NAME": "uAudioHigh",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
vec2 hash22(vec2 p) {
  p = fract(p * vec2(123.34, 456.21));
  p += dot(p, p + 45.32);
  return fract(vec2(p.x * p.y, p.x + p.y));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * uSpeed, 8.0) * 0.785398;
  vec2 tCircle = vec2(cos(t), sin(t));
  
  uv *= uScale;
  uv += tCircle * 0.5;
  
  vec2 g = floor(uv);
  vec2 f = fract(uv) - 0.5;
  
  vec2 h = hash22(g);
  float angle = h.x * 6.2831853 + t * 0.2;
  float c = cos(angle), s = sin(angle);
  mat2 rot = mat2(c, -s, s, c);
  f = rot * f;
  
  vec3 normal = normalize(vec3(f, 0.4 + h.y * 0.3));
  vec3 lightDir = normalize(vec3(tCircle, 0.8));
  
  float diff = max(dot(normal, lightDir), 0.0);
  float spec = pow(max(dot(reflect(-lightDir, normal), vec3(0.0, 0.0, 1.0)), 0.0), 32.0);
  
  float audioSparkle = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5) * 2.5;
  
  vec3 col = vec3(0.0);
  col.r += diff * 0.4 + spec * (uSparkle + audioSparkle);
  col.g += diff * 0.6 + spec * (uSparkle + audioSparkle) * 1.2;
  col.b += diff * 0.9 + spec * (uSparkle + audioSparkle) * 1.5;
  
  col += vec3(0.05, 0.15, 0.3) * (1.0 - length(f));
  col = (1.0 - exp(-col * 1.3));
  
  gl_FragColor = vec4(col, 1.0);
}

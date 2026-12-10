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
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "zoomDepth",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 1.5
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
  vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
  vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
  return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float z = mod(r - t * 0.2, 1.0);
  float id = floor((r - t * 0.2) / 1.0);
  
  float an = complexity;
  float sector = mod(a + t * 0.1, 6.2831853 / an) - (3.14159265 / an);
  vec2 p = vec2(cos(sector), sin(sector)) * r;
  
  float d = abs(p.y) - 0.05 * zoomDepth;
  d = min(d, abs(length(uv) - (0.2 + 0.1 * sin(t))));
  
  float audioReac = 1.0 + audioHigh * 0.5;
  vec3 col = vec3(0.0);
  
  if (d < 0.1) {
    float intensity = smoothstep(0.1, 0.0, d);
    vec3 baseCol = hsv2rgb(vec3(hueShift + r * 0.5 - t * 0.05, 0.8, 1.0));
    col += baseCol * intensity * glowIntensity * audioReac;
  }
  
  float centerGlow = 0.05 / (r + 0.05);
  col += hsv2rgb(vec3(hueShift + 0.5, 0.9, 1.0)) * centerGlow * (0.5 + 0.5 * sin(t));
  
  gl_FragColor = vec4(col, 1.0);
}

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
      "DEFAULT": 5.0,
      "MIN": 2.0,
      "MAX": 10.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.5
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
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
  uv *= zoom;
  
  float t = TIME * speed * 0.2;
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float segs = complexity;
  float an = 3.14159265 * 2.0 / segs;
  a = mod(a, an) - an * 0.5;
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  vec3 col = vec3(0.0);
  float accum = 0.0;
  
  for(int i = 1; i < 5; i++) {
    float fi = float(i);
    p = abs(p) - (0.2 + 0.05 * sin(t));
    p *= mat2(cos(t*0.1), -sin(t*0.1), sin(t*0.1), cos(t*0.1));
    float d = length(p);
    accum += smoothstep(0.05, 0.0, abs(sin(d * 10.0 - t * 2.0)) - 0.02) / fi;
  }
  
  float core = smoothstep(0.8, 0.0, r);
  accum += core * 0.5;
  
  vec3 baseColor = hsv2rgb(vec3(mod(hueShift + r * 0.2 + t * 0.1, 1.0), 0.8, 1.0));
  col = baseColor * accum * glowIntensity;
  col = clamp(col, 0.0, 1.0);
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "vortexTwist",
      "TYPE": "float",
      "DEFAULT": 3,
      "MIN": 0.5,
      "MAX": 8
    },
    {
      "NAME": "colorSaturation",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 2
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    }
  ]
}*/
vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  float t = mod(TIME * speed, 6.2831853);
  vec2 cT = vec2(cos(t), sin(t));
  
  float r = length(uv);
  float a = atan(uv.y, uv.x);
  
  float audioFactor = pow(clamp(audioMed, 0.0, 1.0), 2.5) * 0.4;
  a += sin(r * vortexTwist - cT.x * 2.0) + audioFactor;
  
  vec2 p = vec2(cos(a), sin(a)) * r;
  
  for (int i = 1; i < 4; i++) {
    float fi = float(i);
    p.x += 0.3 / fi * sin(fi * 3.0 * p.y + cT.x * 1.5) + cT.y * 0.1;
    p.y += 0.3 / fi * cos(fi * 3.0 * p.x + cT.y * 1.5) + cT.x * 0.1;
  }
  
  float v = sin(p.x * 4.0) + sin(p.y * 4.0);
  vec3 col = palette(v * 0.25 + hueShift, 
                     vec3(0.5, 0.5, 0.5), 
                     vec3(0.5, 0.5, 0.5), 
                     vec3(1.0, 1.0, 1.0), 
                     vec3(0.0, 0.33, 0.67));
                     
  col = mix(vec3(length(col)), col, colorSaturation);
  col *= (glowIntensity / (abs(v) + 0.2));
  col = clamp(col, 0.0, 1.0);
  
  gl_FragColor = vec4(col, 1.0);
}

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
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.2,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 1.5
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 4.0
    }
  ]
}*/

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
  return a + b * cos(6.28318 * (c * t + d));
}

void main() {
  vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
  uv *= zoom;

  float t = TIME * speed * 0.4;
  
  float d = length(uv);
  float angle = atan(uv.y, uv.x);
  
  angle += sin(d * twist - t) * 0.8;
  
  vec2 p = vec2(cos(angle), sin(angle)) * d;
  
  vec3 col = vec3(0.0);
  vec2 z = p;
  
  for (float i = 0.0; i < 4.0; i++) {
    z = fract(z * 1.5 - t * 0.2) - 0.5;
    
    float len = length(z) * exp(-length(p));
    
    vec3 colStep = palette(
      len * complexity + t * 0.5 + i * 0.2 + hueShift,
      vec3(0.5),
      vec3(0.5),
      vec3(1.0),
      vec3(0.0, 0.33, 0.67)
    );
    
    len = sin(len * 8.0 + t) / 8.0;
    len = abs(len);
    len = pow(0.01 / len, 1.2);
    
    col += colStep * len;
  }
  
  col *= glowIntensity;
  col = (1.0 - exp(-col * 1.3));
  
  float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
  gl_FragColor = vec4(col, alpha);
}
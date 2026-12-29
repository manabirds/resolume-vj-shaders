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
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": -5.0,
      "MAX": 5.0
    }
  ]
}*/

vec3 palette(in float t, in vec3 d) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    return a + b * cos(6.28318 * (c * t + d));
}

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.2;
    
    float d = length(uv);
    float angle = atan(uv.y, uv.x);
    
    uv *= rot(t * 0.2 + d * twist);
    
    vec2 p = uv;
    vec3 col = vec3(0.0);
    float accum = 0.0;
    
    for (float i = 0.0; i < 3.0; i++) {
        p = fract(p * 1.5 - 0.5) - 0.5;
        float len = length(p) * exp(-length(uv));
        
        vec3 colAdd = palette(len * complexity + t + i * 0.33 + hueShift, vec3(0.3, 0.2, 0.1));
        
        len = sin(len * 8.0 + t) / 8.0;
        len = abs(len);
        len = pow(0.01 / len, 1.2);
        
        accum += len;
        col += colAdd * len;
    }
    
    col /= (accum + 0.001);
    col *= smoothstep(1.2, 0.2, d);
    col *= glowIntensity;
    
    // Soft highlight compression
    col = (1.0 - exp(-col * 1.3));
    
    gl_FragColor = vec4(col, 1.0);
}

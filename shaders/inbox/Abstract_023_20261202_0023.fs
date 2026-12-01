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
      "DEFAULT": 3.0,
      "MIN": 1.0,
      "MAX": 6.0
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 4.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    }
  ]
}*/

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    float t = TIME * speed * 0.2;
    
    vec2 p = uv;
    float d = length(p);
    
    float angle = atan(p.y, p.x);
    float r = length(p);
    
    for (float i = 1.0; i < 5.0; i++) {
        if (i > complexity) break;
        p.x += sin(p.y + t + i) * 0.3;
        p.y += cos(p.x - t + i) * 0.3;
    }
    
    float swirl = sin(r * 4.0 - t * 2.0 + angle * 2.0);
    
    vec3 col = palette(
        swirl + hueShift,
        vec3(0.5, 0.5, 0.5),
        vec3(0.5, 0.5, 0.5),
        vec3(1.0, 1.0, 1.0),
        vec3(0.0, 0.33, 0.67)
    );
    
    col *= (1.0 - smoothstep(0.0, 2.0, r));
    col *= glowIntensity;
    
    // Ensure dark background and visibility
    col = clamp(col, 0.0, 1.0);
    
    gl_FragColor = vec4(col, 1.0);
}

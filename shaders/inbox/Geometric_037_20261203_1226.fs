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
    
    // Kaleidoscope symmetry
    float a = atan(uv.y, uv.x);
    float r = length(uv);
    float segments = complexity;
    a = mod(a, 3.14159265 / segments) - (3.14159265 / segments) * 0.5;
    uv = vec2(cos(a), sin(a)) * r;
    
    // Sacred geometry patterns
    vec3 col = vec3(0.0);
    float d = 0.0;
    
    for (float i = 1.0; i < 4.0; i++) {
        uv *= 1.2;
        uv += vec2(sin(t + i), cos(t - i)) * 0.2;
        float pattern = abs(sin(uv.x * 3.1415 + t) * cos(uv.y * 3.1415 - t));
        pattern = smoothstep(0.4, 0.5, pattern);
        
        float ring = abs(fract(r * 3.0 - t * i) - 0.5);
        float line = smoothstep(0.05, 0.0, ring);
        
        float intensity = (pattern + line) / i;
        vec3 colAdd = hsv2rgb(vec3(hueShift + t * 0.1 + i * 0.2, 0.8, 1.0)) * intensity;
        col += colAdd;
    }
    
    col *= glowIntensity;
    col = clamp(col, 0.0, 1.0);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
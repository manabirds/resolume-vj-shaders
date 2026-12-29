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
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.0,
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
    float angle = atan(uv.y, uv.x);
    float radius = length(uv);
    float segments = complexity;
    float a = mod(angle + t, 6.28318 / segments) - (3.14159 / segments);
    vec2 p = vec2(cos(a), sin(a)) * radius;
    
    // Sacred geometry patterns
    float d = 0.0;
    vec3 col = vec3(0.0);
    
    for(int i = 1; i <= 4; i++) {
        float fi = float(i);
        p = abs(p) - (0.2 / fi);
        p *= mat2(cos(t * 0.5), -sin(t * 0.5), sin(t * 0.5), cos(t * 0.5));
        d += length(sin(p * fi * 3.0 + t));
    }
    
    float intensity = 0.05 / abs(d * 0.2 - 0.5);
    intensity = pow(intensity, 1.5) * glowIntensity;
    
    // Center framing and fade out
    intensity *= smoothstep(1.5, 0.2, radius);
    
    vec3 baseCol = hsv2rgb(vec3(hueShift + radius * 0.5 - t * 0.1, 0.8, 1.0));
    col = baseCol * intensity;
    
    // Soft highlight compression
    col = (1.0 - exp(-col * 1.3));
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
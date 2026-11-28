/*{ ...
  "ISFVSN": "2.0",
  "CREDIT": "VJ Shader Artist",
  "DESCRIPTION": "Sacred geometry kaleidoscopic mandala infinite tunnel for Layer 3 overlay",
  "CATEGORIES": ["Geometric", "Kaleidoscope", "Tunnel", "Sacred Geometry"],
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
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 6.0,
      "MIN": 3.0,
      "MAX": 12.0
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -2.0,
      "MAX": 2.0
    },
    {
      "NAME": "strobe",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    uv *= zoom;
    
    // Twist effect
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    a += twist * r - t * 0.2;
    
    // Kaleidoscope symmetry
    float segments = complexity;
    float sector = 2.0 * PI / segments;
    a = mod(a, sector) - sector * 0.5;
    uv = r * vec2(cos(a), sin(a));
    
    // Tunnel effect
    vec2 uv2 = uv;
    float d = length(uv2);
    float id = 1.0 / (d + 0.1) + t;
    
    // Sacred geometry patterns
    float pattern = sin(id * 5.0 + t) * cos(uv.x * complexity * 2.0) * sin(uv.y * complexity * 2.0);
    float geometricLine = smoothstep(0.02, 0.0, abs(pattern) - 0.1);
    
    // Pulse modulation
    float pFactor = 1.0 + pulse * 0.3 * sin(t * 4.0);
    
    // Strobe (default 0.0 for safety)
    float st = 1.0 - strobe * 0.5 * step(0.5, fract(TIME * 8.0));
    
    // Color generation
    float colHue = fract(hueShift + id * 0.05 + r * 0.1);
    vec3 baseColor = hsv2rgb(vec3(colHue, 0.8, 1.0));
    
    vec3 col = baseColor * geometricLine * (1.0 / (r * 1.5 + 0.2)) * pFactor * st;
    
    // Add central glow
    col += baseColor * smoothstep(0.5, 0.0, r) * 0.5;
    
    // Pure black background with luma alpha for Layer 3 Add/Screen blend
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, luma);
}
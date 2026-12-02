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
      "NAME": "pistonRate",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.0,
      "MAX": 4.0
    }
  ]
}*/

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

float box(vec2 p, vec2 b) {
    vec2 d = abs(p) - b;
    return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);
}

float gear(vec2 p, float r, float n, float t) {
    float a = atan(p.y, p.x);
    float d = length(p) - r;
    float teeth = cos(a * n + t) * 0.08;
    return d - teeth;
}

void main() {
    vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    vec3 col = vec3(0.01, 0.01, 0.02);
    
    // Polar coords
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    
    // Central Core rings
    float core = abs(sin(r * 12.0 - t * 3.0)) / (r * 3.0 + 0.1);
    col += palette(r + t * 0.1) * core * 0.4 * glowIntensity;
    
    // Rotating gears
    vec2 p1 = uv;
    float angle = t * 0.5;
    mat2 rot = mat2(cos(angle), -sin(angle), sin(angle), cos(angle));
    vec2 p1r = rot * p1;
    float g1 = gear(p1r, 0.5, complexity, t);
    float gEdge = smoothstep(0.02, 0.0, abs(g1) - 0.01);
    col += vec3(0.2, 0.6, 1.0) * gEdge * glowIntensity;
    
    // Hydraulic pistons
    float pDist = 0.8;
    for(int i=0; i<6; i++) {
        float phi = float(i) * 1.047 + t * 0.2;
        vec2 pos = vec2(cos(phi), sin(phi)) * pDist;
        vec2 pistUv = uv - pos;
        float pBox = box(pistUv, vec2(0.08, 0.2 + 0.1 * sin(t * pistonRate + float(i))));
        float pEdge = smoothstep(0.01, 0.0, pBox);
        col += palette(float(i) * 0.15) * pEdge * 0.9 * glowIntensity;
    }
    
    // Circuit grid lines
    float grid = sin(uv.x * 20.0 + t) * sin(uv.y * 20.0 - t);
    if (r > 0.7 && r < 0.95) {
        col += vec3(0.8, 0.3, 0.1) * smoothstep(0.8, 0.9, grid) * 0.5;
    }

    // Vignette & final tone
    col *= smoothstep(1.5, 0.2, r);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
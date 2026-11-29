/*
{
  "ISFVSN": "2.0",
  "TITLE": "BrutalistGrid",
  "DESCRIPTION": "Minimalist brutalist architecture raymarching, industrial hydraulic grids, stark high-contrast monochrome and accent geometric structures.",
  "CREDIT": "VJ Shader Expert",
  "CATEGORIES": ["Geometric", "Raymarch", "Industrial"],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "zoom",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "roughness",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "accentColor",
      "TYPE": "float",
      "DEFAULT": 0.2,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}
*/

#define MAX_STEPS 64
#define MAX_DIST 40.0
#define SURF_DIST 0.005

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float box(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p, float t) {
    p.xy *= rot(t * 0.1);
    p.yz *= rot(t * 0.08);
    
    vec3 q = p;
    q.xz = mod(q.xz + 2.0, 4.0) - 2.0;
    
    float dBox = box(q, vec3(0.6 + roughness * 0.2, 2.5, 0.6 + roughness * 0.2));
    float dFloor = p.y + 2.0;
    
    return min(dBox, dFloor);
}

vec3 calcNormal(vec3 p, float t) {
    float d = map(p, t);
    vec2 e = vec2(0.001, 0.0);
    vec3 n = d - vec3(
        map(p - e.xyy, t),
        map(p - e.yxy, t),
        map(p - e.yyx, t)
    );
    return normalize(n);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= zoom;
    
    float t = TIME * speed;
    
    vec3 ro = vec3(0.0, 0.0, -6.0 + sin(t * 0.2) * 2.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float dO = 0.0;
    float dS;
    
    for(int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * dO;
        dS = map(p, t);
        dO += dS;
        if(dS < SURF_DIST || dO > MAX_DIST) break;
    }
    
    vec3 col = vec3(0.0);
    
    if(dO < MAX_DIST) {
        vec3 p = ro + rd * dO;
        vec3 n = calcNormal(p, t);
        
        float diff = max(dot(n, normalize(vec3(1.0, 2.0, -1.0))), 0.0);
        float ao = clamp(dO / MAX_DIST, 0.0, 1.0);
        
        vec3 baseCol = vec3(0.15) + 0.1 * sin(vec3(0..0, 1.0, 2.0) + accentColor * 6.28);
        col = baseCol * (diff * 1.5 + (1.0 - ao));
        
        float edge = smoothstep(0.0, 0.1, abs(p.y + 2.0));
        col += vec3(pulse * 0.3) * (1.0 - edge);
        
        vec3 hsv = vec3(hueShift + dO * 0.05, 0.8, 1.0);
        col = mix(col, col * hsv2rgb(hsv), 0.4);
    }
    
    col += vec3(0.02 * length(uv));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    
    gl_FragColor = vec4(col, luma);
}

/*
{
  "ISFVSN": "2.0",
  "TITLE": "Brutalist Monolith",
  "DESCRIPTION": "Minimalist brutalist architecture raymarching with hydraulic grids and stark high-contrast monochrome accent structures for Techno/Industrial visuals.",
  "CREDIT": "Expert VJ Shader Programmer",
  "CATEGORIES": ["Stylize", "Geometric", "Industrial"],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.15,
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
      "NAME": "gridScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 10.0
    },
    {
      "NAME": "accentGlow",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "rotation",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": -3.1416,
      "MAX": 3.1416
    },
    {
      "NAME": "strobe",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}
*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float box(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
    p.xy *= rot(rotation);
    vec3 q = p;
    q.xy = mod(q.xy + 2.0, 4.0) - 2.0;
    float d1 = box(q, vec3(0.6, 0.6, 2.0));
    float d2 = box(p + vec3(0.0, 0.0, sin(TIME * speed * 0.5) * 1.5), vec3(1.0, 1.0, 0.2));
    float d3 = -box(p, vec3(3.0, 3.0, 5.0));
    float scene = max(min(d1, d2), d3);
    return scene;
}

vec3 getNormal(vec3 p) {
    float e = 0.001;
    vec3 n = vec3(
        map(p + vec3(e, 0.0, 0.0)) - map(p - vec3(e, 0.0, 0.0)),
        map(p + vec3(0.0, e, 0.0)) - map(p - vec3(0.0, e, 0.0)),
        map(p + vec3(0.0, 0.0, e)) - map(p - vec3(0.0, 0.0, e))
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

    vec3 ro = vec3(0.0, 0.0, -4.0 + sin(TIME * speed * 0.2) * 0.5);
    vec3 rd = normalize(vec3(uv, 1.2));

    float t = 0.0;
    float d = 0.0;
    for(int i = 0; i < 48; i++) {
        vec3 p = ro + rd * t;
        d = map(p);
        if(d < 0.001 || t > 15.0) break;
        t += d * 0.7;
    }

    vec3 col = vec3(0.0);
    float alpha = 0.0;

    if(t < 15.0) {
        vec3 p = ro + rd * t;
        vec3 n = getNormal(p);
        float diff = max(dot(n, normalize(vec3(1.0, 2.0, -1.0))), 0.0);
        
        vec3 baseColor = hsv2rgb(vec3(hueShift + p.z * 0.05, 0.8, 1.0));
        col = baseColor * (diff + 0.1) * accentGlow;
        
        float grid = step(0.9, fract(p.x * gridScale)) * step(0.9, fract(p.y * gridScale));
        col += vec3(grid * 0.5);
        
        alpha = clamp(1.0 - (t / 12.0), 0.0, 1.0);
    }

    if(strobe > 0.0) {
        float st = step(0.5, fract(TIME * 10.0 * strobe));
        col *= mix(1.0, st, 0.5);
    }

    gl_FragColor = vec4(col, alpha);
}
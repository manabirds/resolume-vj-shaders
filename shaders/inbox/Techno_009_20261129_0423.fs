/*
{
  "ISFVSN": "2.0",
  "TITLE": "Brutalist Monolith",
  "DESCRIPTION": "Minimalist brutalist architecture raymarching with stark monochrome geometry for industrial techno.",
  "CREDIT": "Expert VJ",
  "CATEGORIES": ["Overlay", "Geometric", "Industrial"],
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
      "NAME": "gridScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "depth",
      "TYPE": "float",
      "DEFAULT": 1.5,
      "MIN": 0.5,
      "MAX": 3.0
    },
    {
      "NAME": "rotation",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": -3.14,
      "MAX": 3.14
    }
  ]
}
*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
    p.xy *= rot(rotation + TIME * 0.1 * speed);
    vec3 q = p;
    q.xy = mod(q.xy + gridScale, gridScale * 2.0) - gridScale;
    float box = sdBox(q, vec3(0.4, 0.4, depth));
    float core = length(p.xy) - 0.2 + sin(TIME * speed + p.z * 2.0) * 0.05 * pulse;
    return min(box, core);
}

vec3 getNormal(vec3 p) {
    float d = 0.001;
    vec3 e = vec3(0.001, 0.0, 0.0);
    vec3 n = map(p) - vec3(map(p - e.xyy), map(p - e.yxy), map(p - e.yyx));
    return normalize(n);
}

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float t = 0.0;
    float d = 0.0;
    for(int i = 0; i < 48; i++) {
        vec3 p = ro + rd * t;
        d = map(p);
        if(d < 0.001 || t > 10.0) break;
        t += d;
    }
    
    vec3 col = vec3(0.0);
    float alpha = 0.0;
    
    if(t < 10.0) {
        vec3 p = ro + rd * t;
        vec3 n = getNormal(p);
        float diff = max(dot(n, normalize(vec3(1.0, 2.0, -1.0))), 0.0);
        
        vec3 baseCol = hsv2rgb(vec3(hueShift + p.z * 0.1, 0.8, 1.0));
        col = baseCol * (diff * 0.8 + 0.2);
        col += pow(max(1.0 - t / 10.0, 0.0), 2.0) * 0.3;
        
        alpha = dot(col, vec3(0.299, 0.587, 0.114));
    }
    
    gl_FragColor = vec4(col, alpha);
}

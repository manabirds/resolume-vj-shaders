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
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "gateOpen",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "detailDensity",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.5,
      "MAX": 2.0
    }
  ]
}*/

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

float box(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, float t) {
    p.xy *= rot(t * 0.1);
    vec3 q = p;
    q.z = mod(q.z + t * 2.0, 6.0) - 3.0;
    
    float corridors = -box(q, vec3(2.5, 2.5, 10.0));
    
    vec3 gp = q;
    float gateOffset = (1.0 - gateOpen) * 1.5;
    gp.x = abs(gp.x) - 1.2 - gateOffset;
    float gates = box(gp, vec3(0.8, 2.2, 0.2));
    
    vec3 tp = q;
    tp.xy = abs(tp.xy) - 1.8;
    tp.xy *= rot(0.785);
    float trusses = box(tp, vec3(0.15 * detailDensity, 0.15 * detailDensity, 3.0));
    
    float d = min(gates, trusses);
    d = max(d, corridors);
    return d;
}

vec3 getHue(float h) {
    vec3 col = clamp(abs(fract(h + vec3(0.0, 0.333, 0.667)) * 6.0 - 3.0) - 1.0, 0.0, 1.0);
    return col * col * (3.0 - 2.0 * col);
} 

void main(void) {
    vec2 uv = (gl_FragCoord.xy * 2.0 - RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    vec3 ro = vec3(0.0, 0.0, -t * 2.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    rd.xy *= rot(sin(t * 0.2) * 0.2);
    
    float d = 0.0;
    float acc = 0.0;
    for(int i = 0; i < 64; i++) {
        vec3 p = ro + rd * d;
        float h = map(p, t);
        if(h < 0.001 || d > 30.0) break;
        d += h;
        acc += 0.1;
    }
    
    vec3 baseCol = getHue(hueShift + t * 0.05 + d * 0.02);
    vec3 col = baseCol * acc * 0.15 * glowIntensity;
    col = clamp(col, 0.0, 1.0);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
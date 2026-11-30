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
      "NAME": "gridScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 0.5,
      "MAX": 5.0
    },
    {
      "NAME": "depthMod",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.1,
      "MAX": 1.5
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

float map(vec3 p) {
    p.xy *= rot(TIME * 0.05 * speed);
    vec3 q = p;
    q.xy = mod(q.xy, 2.0) - 1.0;
    float d1 = box(q, vec3(0.4, 0.4, 2.0));
    
    vec3 r = p;
    r.z = mod(r.z, 1.5) - 0.75;
    float d2 = length(r.xy) - 0.1 * depthMod;
    
    return max(-d2, d1);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 ro = vec3(0.0, 0.0, TIME * 0.5 * speed);
    vec3 rd = normalize(vec3(uv, 1.0));
    rd.xz *= rot(sin(TIME * 0.1 * speed) * 0.2);
    
    float t = 0.0;
    float acc = 0.0;
    for(int i = 0; i < 40; i++) {
        vec3 p = ro + rd * t;
        float d = map(p);
        if(d < 0.001 || t > 20.0) break;
        t += d;
        acc += 1.0;
    }
    
    float base = clamp(t / 20.0, 0.0, 1.0);
    vec3 col = vec3(0.02, 0.02, 0.03);
    
    float beam = smoothstep(0.0, 1.0, acc / 40.0);
    vec3 accent = vec3(0.7, 0.75, 0.8) * (1.0 - base);
    col += accent * beam * glowIntensity;
    
    // Hue shift application
    if (hueShift > 0.0) {
        col.rgb = mix(col.rgb, col.gbr, hueShift);
    }
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
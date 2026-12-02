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
      "NAME": "gateSize",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.1,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.9,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "complexity",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 4.0
    }
  ]
}*/

const int MAX_STEPS = 45;
const float SURF_DIST = 0.005;
const float MAX_DIST = 35.0;

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float box(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p, float t) {
    p.xy *= rot(p.z * 0.1);
    vec3 q = p;
    q.z = mod(p.z + t * 2.0, 4.0) - 2.0;
    
    float corridor = 2.2 - length(p.xy);
    float gates = box(q, vec3(1.2, 1.2, 0.2)) - 0.1;
    gates = max(gates, -(length(p.xy) - gateSize * 1.5));
    
    float d = max(corridor, -gates);
    
    vec3 rp = q;
    rp.xy = abs(rp.xy) - 1.0;
    float trusses = box(rp, vec3(0.08, 0.08, 1.0));
    d = min(d, trusses);
    
    return d;
}

vec3 getNormal(vec3 p, float t) {
    float d = map(p, t);
    vec2 e = vec2(0.002, 0);
    vec3 n = d - vec3(
        map(p - e.xyy, t),
        map(p - e.yxy, t),
        map(p - e.yyx, t)
    );
    return normalize(n);
}

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.0, 0.33, 0.67) + hueShift;
    return a + b * cos(6.28318 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    
    vec3 ro = vec3(0.0, 0.0, -t);
    vec3 rd = normalize(vec3(uv, 1.0 - 0.2 * length(uv)));
    
    float dO = 0.0;
    float colAcc = 0.0;
    
    for(int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * dO;
        float dS = map(p, t);
        dO += dS;
        if(dS < SURF_DIST || dO > MAX_DIST) {
            if(dS < SURF_DIST) {
                colAcc += (1.0 - float(i) / float(MAX_STEPS));
            }
            break;
        }
    }
    
    vec3 p = ro + rd * dO;
    vec3 n = getNormal(p, t);
    
    float diff = max(dot(n, normalize(vec3(1, 2, -1))), 0.0);
    vec3 baseCol = palette(length(p.xy) * 0.2 + t * 0.1);
    
    vec3 finalCol = baseCol * (diff + 0.3) * colAcc * glowIntensity;
    finalCol *= smoothstep(MAX_DIST, 2.0, dO);
    
    float maxChannel = max(finalCol.r, max(finalCol.g, finalCol.b));
    float alpha = clamp(maxChannel * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(finalCol, alpha);
}
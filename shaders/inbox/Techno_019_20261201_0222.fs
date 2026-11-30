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
      "NAME": "roughness",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "glowIntensity",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "depth",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.2,
      "MAX": 2.0
    }
  ]
}*/

const int MAX_STEPS = 40;
const float SURF_DIST = 0.01;
const float MAX_DIST = 20.0;

mat2 rot(float a) {
    float s = sin(a), c = cos(a);
    return mat2(c, -s, s, c);
}

float box(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
    p.z += TIME * speed * 0.5;
    p.xy *= rot(TIME * 0.05 * speed);
    vec3 q = mod(p, 4.0) - 2.0;
    float b1 = box(q, vec3(0.8 * depth, 0.8 * depth, 0.2));
    float cyl = length(q.xy) - 0.3;
    return mix(b1, cyl, roughness);
}

vec3 getNormal(vec3 p) {
    float d = map(p);
    vec2 e = vec2(0.01, 0.0);
    vec3 n = d - vec3(
        map(p - e.xyy),
        map(p - e.yxy),
        map(p - e.yyx)
    );
    return normalize(n);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float dO = 0.0;
    float colAcc = 0.0;
    
    for(int i = 0; i < MAX_STEPS; i++) {
        vec3 p = ro + rd * dO;
        float dS = map(p);
        dO += dS;
        if(dS < SURF_DIST || dO > MAX_DIST) break;
        colAcc += 1.0;
    }
    
    float shade = clamp(colAcc / float(MAX_STEPS), 0.0, 1.0);
    vec3 p = ro + rd * dO;
    vec3 n = getNormal(p);
    
    float diff = max(dot(n, normalize(vec3(1.0, 2.0, -1.0))), 0.0);
    float bg = 0.02 + 0.05 * length(uv);
    vec3 finalCol = mix(vec3(bg), vec3(0.1, 0.12, 0.15) * diff + vec3(0.02), shade * glowIntensity);
    
    vec3 tint = vec3(0.5 + 0.5 * cos(hueShift * 6.28 + vec3(0.0, 1.0, 2.0)));
    finalCol *= tint;
    
    gl_FragColor = vec4(finalCol, 1.0);
}
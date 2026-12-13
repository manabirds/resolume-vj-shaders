/*{
  "ISFVSN": "2.0",
  "CATEGORIES": [
    "Techno"
  ],
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "hueShift",
      "TYPE": "float",
      "DEFAULT": 0.55,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "metalRoughness",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.1,
      "MAX": 1.5
    },
    {
      "NAME": "structureScale",
      "TYPE": "float",
      "DEFAULT": 2.0,
      "MIN": 1.0,
      "MAX": 5.0
    },
    {
      "NAME": "laserColor",
      "TYPE": "color",
      "DEFAULT": [1.0, 0.1, 0.2, 1.0]
    }
  ]
}*/
vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float box(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p, float t) {
    p.z = mod(p.z + t * 2.0, 6.0) - 3.0;
    vec3 q = p;
    q.xy = abs(q.xy) - 1.2;
    float d1 = box(q, vec3(0.4 * structureScale, 1.5, 0.2));
    float d2 = box(p, vec3(1.8, 0.2, 0.2));
    return min(d1, d2);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    
    float d = 0.0;
    float od = 0.0;
    for(int i = 0; i < 32; i++) {
        vec3 p = ro + rd * d;
        float dt = map(p, t);
        if(dt < 0.001 || d > 15.0) break;
        od = dt;
        d += dt * 0.8;
    }
    
    vec3 col = vec3(0.0);
    if(d < 15.0) {
        vec3 p = ro + rd * d;
        vec2 e = vec2(0.001, 0.0);
        vec3 n = normalize(vec3(
            map(p + e.xyy, t) - map(p - e.xyy, t),
            map(p + e.yxy, t) - map(p - e.yxy, t),
            map(p + e.yyx, t) - map(p - e.yyx, t)
        ));
        
        vec3 lightPos = vec3(sin(t) * 2.0, cos(t) * 2.0, -1.0);
        vec3 lightDir = normalize(lightPos - p);
        
        float diff = max(dot(n, lightDir), 0.0);
        float spec = pow(max(dot(reflect(-lightDir, n), -rd), 0.0), 32.0) * metalRoughness;
        
        vec3 baseMetal = hsv2rgb(vec3(hueShift, 0.2, 0.15));
        col = baseMetal * (diff + 0.1) + vec3(spec);
        
        float edgeGlow = smoothstep(0.1, 0.0, abs(p.x)) * (0.5 + 0.5 * audioBass);
        col += laserColor.rgb * edgeGlow * 1.5;
    }
    
    float vignette = 1.0 - length(uv) * 0.5;
    col *= vignette;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

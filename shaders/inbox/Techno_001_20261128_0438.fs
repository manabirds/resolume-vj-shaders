/*{
  "ISFVSN": "2.0",
  "TYPE": "IMAGE",
  "LABEL": "Brutalist Grid",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "gridDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "morphState", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "edgeGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "pillarHeight", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 2.0 },
    { "NAME": "fogDensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }
  ]
}*/

#define MAX_STEPS 64
#define SURF_DIST 0.002
#define MAX_DIST 40.0

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b) {
    vec3 q = abs(p) - b;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0);
}

float map(vec3 p) {
    vec3 q = p;
    float spacing = 4.0 / gridDensity;
    vec2 id = floor((q.xz + spacing * 0.5) / spacing);
    q.xz = mod(q.xz + spacing * 0.5, spacing) - spacing * 0.5;
    
    float hOffset = sin(id.x * 1.3 + id.y * 1.7 + TIME * speed * 2.0) * 0.5 + 0.5;
    float h = pillarHeight * (1.0 + hOffset * morphState * 2.0);

    float dBox = sdBox(q, vec3(0.8, h, 0.8));

    vec3 qCut = q;
    qCut.y -= clamp(qCut.y, -h, h);
    float dCut = length(qCut.xz) - 0.4 * morphState;
    
    float d = max(dBox, -dCut);
    float dFloor = p.y + 2.0;

    return min(d, dFloor);
}

vec3 calcNormal(vec3 p) {
    vec2 e = vec2(0.005, 0.0);
    return normalize(vec3(
        map(p + e.xyy) - map(p - e.xyy),
        map(p + e.yxy) - map(p - e.yxy),
        map(p + e.yyx) - map(p - e.yyx)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    float t = TIME * speed * 0.5;
    vec3 ro = vec3(sin(t * 0.3) * 2.0, 2.5 + sin(t * 0.2), t * 4.0);
    vec3 ta = ro + vec3(cos(t * 0.3) * 0.5, -0.3 + sin(t * 0.4) * 0.2, 1.0);
    
    vec3 ww = normalize(ta - ro);
    vec3 uu = normalize(cross(vec3(0.0, 1.0, 0.0), ww));
    vec3 vv = cross(ww, uu);
    vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.2 * ww);

    float d = 0.0;
    float accGlow = 0.0;
    vec3 p = ro;
    
    for(int i = 0; i < MAX_STEPS; i++) {
        p = ro + rd * d;
        float ds = map(p);
        if(abs(ds) < SURF_DIST || d > MAX_DIST) break;
        d += ds * 0.7;
        accGlow += 0.01 / (0.1 + abs(ds));
    }

    vec3 col = vec3(0.02);
    
    if(d < MAX_DIST) {
        vec3 n = calcNormal(p);
        vec3 lightDir = normalize(vec3(0.5, 0.8, -0.4));
        float diff = max(dot(n, lightDir), 0.0);
        float ao = clamp(map(p + n * 0.2) / 0.2, 0.0, 1.0);
        
        vec3 baseCol = vec3(0.25, 0.27, 0.30);
        col = baseCol * (diff * 0.8 + 0.2) * ao;
        
        float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        col += vec3(rim * 0.3);
    }

    float fog = 1.0 - exp(-d * fogDensity * 0.08);
    vec3 fogCol = vec3(0.01, 0.02, 0.04);
    col = mix(col, fogCol, fog);

    vec3 accentCol = hsv2rgb(vec3(hueShift, 0.75, 1.0));
    col += accentCol * accGlow * edgeGlow * 0.05;

    vec2 q = gl_FragCoord.xy / RENDERSIZE.xy;
    col *= pow(16.0 * q.x * q.y * (1.0 - q.x) * (1.0 - q.y), 0.15);

    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    gl_FragColor = vec4(col, luma);
}
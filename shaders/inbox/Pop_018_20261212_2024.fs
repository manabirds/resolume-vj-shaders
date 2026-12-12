/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "heartScale", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.5, "MAX": 2.2 },
    { "NAME": "sparkleDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 },
    { "NAME": "glossIntensity", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.3, "MAX": 1.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "candyColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] }
  ]
}*/
float sdHeart(vec2 p) {
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - sqrt(2.0)/4.0;
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)),
                    dot(p - 0.5 * max(p.x + p.y, 0.0), p - 0.5 * max(p.x + p.y, 0.0)))) * sign(p.x - p.y);
}

float sdStar(vec2 p, float r, float n, float m) {
    float an = 3.1415927 / n;
    float en = 3.1415927 / m;
    vec2 acs = vec2(cos(an), sin(an));
    vec2 ecs = vec2(cos(en), sin(en));
    float bn = mod(atan(p.x, p.y), 2.0 * an) - an;
    p = length(p) * vec2(cos(bn), abs(sin(bn)));
    p -= r * acs;
    p += ecs * clamp(-dot(p, ecs), 0.0, r * acs.y / ecs.y);
    return length(p) * sign(p.x);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(loopT), sin(loopT));
    float beat = pow(0.5 + 0.5 * cos(phase * 6.2831853), 4.0) * (0.3 + 0.7 * audioBass);
    
    vec3 col = vec3(0.0);
    
    // Main Plump Glossy Heart
    vec2 hUv = uv / heartScale;
    hUv.y -= 0.1 + sin(loopT) * 0.05 + beat * 0.08;
    hUv *= 1.8;
    float dH = sdHeart(hUv);
    
    if (dH < 0.05) {
        float depth = sqrt(max(0.0, 0.25 - dH * dH));
        vec3 N = normalize(vec3(dFdx(dH), dFdy(dH), -depth * 2.0));
        vec3 L = normalize(vec3(-0.4 + tCircle.x * 0.2, 0.6 + tCircle.y * 0.2, -1.0));
        vec3 V = vec3(0.0, 0.0, -1.0);
        vec3 H = normalize(L + V);
        
        float diff = max(dot(N, L), 0.0);
        float spec = pow(max(dot(N, H), 0.0), 32.0) * glossIntensity;
        float rim = pow(1.0 - max(dot(N, V), 0.0), 3.0);
        
        vec3 base = candyColor.rgb;
        col = base * (0.4 + 0.6 * diff) + vec3(1.0, 0.9, 0.95) * spec + vec3(1.0, 0.6, 0.9) * rim;
    }
    col += candyColor.rgb * smoothstep(0.12, 0.0, dH) * glowIntensity * 0.8;
    
    // Sparkles and Floating Stars
    for (int i = 0; i < 6; i++) {
        float fi = float(i);
        float ang = fi * 1.047 + loopT * 0.5;
        float rad = 0.55 + 0.15 * sin(fi * 2.0 + loopT);
        vec2 starPos = vec2(cos(ang), sin(ang)) * rad;
        vec2 sUv = uv - starPos;
        float dS = sdStar(sUv, 0.06 * sparkleDensity, 4.0, 2.2);
        float sGlow = 0.015 / (abs(dS) + 0.01) * glowIntensity;
        vec3 starCol = mix(vec3(1.0, 0.9, 0.2), vec3(0.2, 0.9, 1.0), sin(fi + loopT) * 0.5 + 0.5);
        col += starCol * sGlow * (0.8 + 0.4 * sin(fi * 3.0 + loopT * 2.0));
    }
    
    // Hue Shift
    if (hueShift > 0.001) {
        float a = hueShift * 6.2831853;
        mat3 rot = mat3(0.299, 0.587, 0.114, 0.299, 0.587, 0.114, 0.299, 0.587, 0.114) +
                   mat3(0.701, -0.587, -0.114, -0.299, 0.413, -0.114, -0.300, -0.588, 0.886) * cos(a) +
                   mat3(-0.168, -0.330, 0.497, -0.328, 0.035, 0.292, 1.250, -1.050, -0.203) * sin(a);
        col = clamp(rot * col, 0.0, 2.0);
    }
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

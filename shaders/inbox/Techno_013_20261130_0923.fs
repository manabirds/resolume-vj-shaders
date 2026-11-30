/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "monolithHeight", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "fogDensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 2.5 },
    { "NAME": "lightIntensity", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "pulseAudio", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

vec3 hsv2rgb(vec3 c) {
    vec4 K = vec4(1.0, 2.0 / 3.0, 1.0 / 3.0, 3.0);
    vec3 p = abs(fract(c.xxx + K.xyz) * 6.0 - K.www);
    return c.z * mix(K.xxx, clamp(p - K.xxx, 0.0, 1.0), c.y);
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float map(vec3 p) {
    float t = TIME * speed * 0.5;
    vec3 q = p;
    vec2 gridID = floor((q.xz + 2.0) / 4.0);
    q.xz = mod(q.xz + 2.0, 4.0) - 2.0;
    
    float hNoise = sin(gridID.x * 1.5 + t) * cos(gridID.y * 1.5 + t * 0.7);
    float h = (hNoise * 0.5 + 0.5) * monolithHeight * (1.0 + pulseAudio * 1.2) + 0.5;
    
    float dBox = sdBox(q - vec3(0.0, h * 0.5 - 2.0, 0.0), vec3(0.8, h, 0.8));
    float dGround = p.y + 2.0;
    return min(dBox, dGround);
}

vec3 getNormal(vec3 p) {
    vec2 e = vec2(0.003, 0.0);
    return normalize(vec3(
        map(p + e.xyy) - map(p - e.xyy),
        map(p + e.yxy) - map(p - e.yxy),
        map(p + e.yyx) - map(p - e.yyx)
    ));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    float t = TIME * speed * 0.4;
    
    vec3 ro = vec3(sin(t * 0.3) * 3.0, 2.5 + sin(t * 0.2) * 1.0, t * 6.0);
    vec3 target = ro + vec3(sin(t * 0.5) * 0.5, -0.3 + cos(t * 0.4) * 0.2, 1.0);
    
    vec3 ww = normalize(target - ro);
    vec3 uu = normalize(cross(ww, vec3(0.0, 1.0, 0.0)));
    vec3 vv = cross(uu, ww);
    vec3 rd = normalize(uv.x * uu + uv.y * vv + 1.2 * ww);

    float d = 0.0;
    float tMax = 40.0;
    for (int i = 0; i < 64; i++) {
        vec3 p = ro + rd * d;
        float h = map(p);
        if (h < 0.001 || d > tMax) break;
        d += h * 0.75;
    }

    vec3 col = vec3(0.02);
    if (d < tMax) {
        vec3 p = ro + rd * d;
        vec3 n = getNormal(p);
        vec3 lightDir = normalize(vec3(0.6, 0.8, -0.5));
        float diff = max(dot(n, lightDir), 0.0);
        float amb = 0.15;
        float fresnel = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
        
        vec3 baseColor = vec3(diff * 0.7 + amb) * lightIntensity;
        baseColor += vec3(fresnel * 1.2);
        
        if (hueShift > 0.01) {
            vec3 accent = hsv2rgb(vec3(hueShift, 0.85, 1.0));
            baseColor = mix(baseColor, accent * (diff + fresnel), 0.4);
        }
        
        float fog = 1.0 - exp(-d * fogDensity * 0.04);
        col = mix(baseColor, vec3(0.01, 0.01, 0.03), fog);
    }

    float luma = max(col.r, max(col.g, col.b));
    gl_FragColor = vec4(col, luma);
}
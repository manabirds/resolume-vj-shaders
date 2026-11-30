/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "blockDensity", "TYPE": "float", "DEFAULT": 20.0, "MIN": 5.0, "MAX": 50.0 },
    { "NAME": "chromaticAberration", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "scanlineDepth", "TYPE": "float", "DEFAULT": 0.25, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioPulse", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

float hash21(vec2 p) {
    p = fract(p * vec2(234.34, 435.345));
    p += dot(p, p + 34.23);
    return fract(p.x * p.y);
}

vec3 palette(float t, vec3 a, vec3 b, vec3 c, vec3 d) {
    return a + b * cos(6.28318 * (c * t + d));
}

float sdBox(vec3 p, vec3 b) {
    vec3 d = abs(p) - b;
    return min(max(d.x, max(d.y, d.z)), 0.0) + length(max(d, 0.0));
}

float sceneSDF(vec3 p, float t) {
    vec3 q = p;
    q.z -= t * 3.0;
    
    vec3 cell = floor((q + 1.0) / 2.0);
    q = mod(q + 1.0, 2.0) - 1.0;
    
    float rnd = hash21(cell.xz);
    
    if (rnd < glitchIntensity * 0.6) {
        float shift = (hash21(cell.xy + floor(t * 12.0)) - 0.5) * 0.8 * glitchIntensity;
        q.x += shift;
    }
    
    float size = 0.25 + 0.1 * sin(t * 2.0 + cell.x + cell.z) + audioPulse * 0.08;
    float box = sdBox(q, vec3(size));
    float frame = sdBox(q, vec3(size * 1.1)) - 0.02;
    return max(box, -frame);
}

vec3 calcNormal(vec3 p, float t) {
    vec2 e = vec2(0.005, 0.0);
    return normalize(vec3(
        sceneSDF(p + e.xyy, t) - sceneSDF(p - e.xyy, t),
        sceneSDF(p + e.yxy, t) - sceneSDF(p - e.yxy, t),
        sceneSDF(p + e.yyx, t) - sceneSDF(p - e.yyx, t)
    ));
}

vec3 render(vec2 uv) {
    float t = TIME * speed;
    
    float blockY = floor(uv.y * blockDensity);
    float gNoise = hash21(vec2(blockY, floor(t * 10.0)));
    if (gNoise < glitchIntensity * 0.5) {
        uv.x += (hash21(vec2(blockY, floor(t * 16.0))) - 0.5) * 0.15 * glitchIntensity;
    }

    vec3 ro = vec3(0.0, 0.0, 3.0);
    vec3 rd = normalize(vec3(uv, -1.2));
    
    float d = 0.0;
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 35; i++) {
        vec3 p = ro + rd * d;
        float dist = sceneSDF(p, t);
        if (dist < 0.005) {
            vec3 n = calcNormal(p, t);
            vec3 lightDir = normalize(vec3(0.5, 0.8, 1.0));
            float diff = max(dot(n, lightDir), 0.1);
            float rim = pow(1.0 - max(dot(-rd, n), 0.0), 3.0);
            
            vec3 baseColor = palette(
                hueShift + p.z * 0.08 + t * 0.1,
                vec3(0.5, 0.5, 0.5),
                vec3(0.5, 0.5, 0.5),
                vec3(1.0, 1.0, 1.0),
                vec3(0.0, 0.33, 0.67)
            );
            
            col = baseColor * (diff * 0.7 + rim * 0.8);
            break;
        }
        d += dist * 0.7;
        if (d > 18.0) break;
    }
    
    vec3 fogColor = palette(hueShift + 0.5, vec3(0.2), vec3(0.3), vec3(1.0), vec3(0.2, 0.5, 0.8));
    col = mix(col, fogColor * 0.3, smoothstep(2.0, 16.0, d));
    
    return col;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / RENDERSIZE.y;
    
    float ca = chromaticAberration * 0.02 * (1.0 + audioPulse * 0.5);
    
    float r = render(uv + vec2(ca, 0.0)).r;
    float g = render(uv).g;
    float b = render(uv - vec2(ca, 0.0)).b;
    
    vec3 finalCol = vec3(r, g, b);
    
    float scanline = sin(gl_FragCoord.y * 1.2) * 0.5 + 0.5;
    finalCol *= mix(1.0, scanline, scanlineDepth);
    
    float vign = 1.0 - length(uv * 0.7);
    finalCol *= clamp(vign, 0.2, 1.0);
    
    float luma = max(finalCol.r, max(finalCol.g, finalCol.b));
    gl_FragColor = vec4(finalCol, clamp(luma, 0.0, 1.0));
}
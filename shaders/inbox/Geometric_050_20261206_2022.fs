/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Infinite glowing sacred geometric polygon tunnel.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.5 },
    { "NAME": "symmetry", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 },
    { "NAME": "twist", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "tunnelRadius", "TYPE": "float", "DEFAULT": 1.8, "MIN": 1.0, "MAX": 3.5 },
    { "NAME": "complexity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 },
    { "NAME": "pulseSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define PI 3.14159265359

mat2 rot(float a) {
    float c = cos(a), s = sin(a);
    return mat2(c, -s, s, c);
}

vec3 palette(float t) {
    vec3 a = vec3(0.5, 0.5, 0.5);
    vec3 b = vec3(0.5, 0.5, 0.5);
    vec3 c = vec3(1.0, 1.0, 1.0);
    vec3 d = vec3(0.15, 0.45, 0.75);
    return a + b * cos(6.28318 * (c * t + d + hueShift));
}

float map(vec3 p, float t) {
    p.xy *= rot(p.z * 0.15 * twist + t * 0.2);
    float r = length(p.xy);
    float a = atan(p.y, p.x);
    float n = floor(symmetry);
    float sector = 2.0 * PI / n;
    a = mod(a + 0.5 * sector, sector) - 0.5 * sector;
    vec2 cp = vec2(cos(a), sin(a)) * r;
    cp.x -= tunnelRadius;

    float zRepeat = 1.2 / complexity;
    float idZ = floor((p.z + 0.5 * zRepeat) / zRepeat);
    cp *= rot(idZ * 0.4 + t * 0.5);

    vec2 d = abs(cp) - vec2(0.18, 0.04);
    float dBox = length(max(d, 0.0)) + min(max(d.x, d.y), 0.0);

    float rings = abs(fract(p.z * complexity * 0.8) - 0.5) - 0.02;
    return max(dBox, -rings);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;

    vec3 ro = vec3(0.0, 0.0, t * 2.0);
    vec3 rd = normalize(vec3(uv, 1.0 - length(uv) * 0.25));
    rd.xy *= rot(sin(t * 0.3) * 0.2);

    float dist = 0.0;
    float totalGlow = 0.0;
    vec3 p = ro;

    for (int i = 0; i < 38; i++) {
        p = ro + rd * dist;
        float d = map(p, t);
        float pulse = 0.85 + 0.15 * sin(p.z * 1.5 - t * pulseSpeed * 3.0);
        totalGlow += (0.015 / (abs(d) + 0.04)) * pulse;
        if (abs(d) < 0.008 || dist > 20.0) break;
        dist += d * 0.65;
    }

    vec3 col = vec3(0.0);
    if (dist < 20.0) {
        vec3 edgeCol = palette(p.z * 0.08 + t * 0.1);
        col += edgeCol * (totalGlow * glowIntensity * 0.08);
        col += palette(p.z * 0.1) * smoothstep(0.03, 0.0, abs(map(p, t))) * 0.8;
    } else {
        col += palette(t * 0.1) * totalGlow * 0.03 * glowIntensity;
    }

    col *= exp(-0.06 * dist);
    col = col / (1.0 + col * 0.6);

    gl_FragColor = vec4(col, 1.0);
}
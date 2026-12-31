/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Colossal interlocking steel monoliths slide apart along a central axis under a harsh industrial spotlight while glowing orange safety warning strips pulse rhythmically.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.8, "MAX": 4.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uLightAngle", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.14 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
float map(vec3 p, float t) {
    p.z = mod(p.z + t * 2.0, 6.0) - 3.0;
    vec3 q = abs(p);
    float dBox = max(q.x - 1.5, max(q.y - 1.2, q.z - 0.8));
    float dSlot = max(q.x - 1.2, max(q.y - 0.9, -q.z));
    return max(dBox, -dSlot);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed * 0.4, 8.0);
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.2));
    float d = 0.0, acc = 0.0;
    for (int i = 0; i < 32; i++) {
        vec3 p = ro + rd * d;
        float h = map(p, t);
        if (h < 0.005 || d > 12.0) break;
        d += h;
        acc += 1.0;
    }
    vec3 col = vec3(0.0);
    if (d < 12.0) {
        vec3 p = ro + rd * d;
        vec3 lightPos = vec3(sin(uLightAngle * 6.28), 2.5, -1.0);
        vec3 lDir = normalize(lightPos - p);
        float nDotL = max(dot(lDir, vec3(0.0, 0.0, -1.0)), 0.1);
        float bass = shapeAudio(audioBass);
        vec3 matCol = vec3(0.18, 0.2, 0.24) + vec3(0.8, 0.25, 0.05) * bass * step(abs(p.y), 0.1);
        col = matCol * nDotL * (1.0 / (1.0 + d * d * 0.1));
        col += vec3(0.9, 0.3, 0.05) * pow(max(dot(rd, reflect(lDir, vec3(0,0,-1))), 0.0), 16.0) * uGlow;
    }
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}

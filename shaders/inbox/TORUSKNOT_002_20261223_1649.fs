/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] 3D parametric (p, q) torus knot neon tube for LED overlay.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
#define PI 3.14159265359
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= uScale;
    float t = mod(TIME * uSpeed, 8.0) * (2.0 * PI / 8.0);
    vec3 col = vec3(0.0);
    float audio = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float minDist = 10.0;
    for (int i = 0; i < 40; i++) {
        float phi = float(i) * (2.0 * PI / 40.0);
        float r = 0.4 + 0.1 * cos(uKnotQ * phi);
        vec3 p3 = vec3(r * cos(uKnotP * phi), r * sin(uKnotP * phi), 0.15 * sin(uKnotQ * phi));
        float c = cos(t), s = sin(t);
        mat3 rotX = mat3(1, 0, 0, 0, c, -s, 0, s, c);
        mat3 rotY = mat3(c, 0, s, 0, 1, 0, -s, 0, c);
        p3 = rotY * (rotX * p3);
        vec2 p2 = p3.xy / (1.0 + p3.z * 0.5);
        float d = length(uv - p2);
        minDist = min(minDist, d);
    }
    float glow = uTubeRadius / (minDist + 0.002);
    vec3 tubeCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.9, 0.1, 1.0), 0.5 + 0.5 * sin(t));
    col += tubeCol * glow * (0.8 + audio * 2.0);
    col = smoothstep(0.02, 0.08, col);
    col = (1.0 - exp(-col * 1.3));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

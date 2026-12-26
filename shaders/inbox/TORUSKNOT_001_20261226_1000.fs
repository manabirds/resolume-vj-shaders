/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A 3D parametric (p, q) torus knot neon tube twists gracefully through space on a pure pitch-black background with wide negative space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uKnotP", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 7.0 }, { "NAME": "uKnotQ", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 9.0 }, { "NAME": "uTubeRadius", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.4, "MAX": 1.6 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ]}*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 col = vec3(0.0);
    float minDist = 10.0;
    float depth = 0.0;
    float midBoost = shapeAudio(uAudioMid);
    float cy = cos(t), sy = sin(t);
    float cx = cos(t * 0.7), sx = sin(t * 0.7);
    for(int i = 0; i < 40; i++) {
        float phi = float(i) * 0.1570796;
        float r = 0.25 * (2.0 + sin(uKnotQ * phi));
        float x = r * cos(uKnotP * phi);
        float y = r * sin(uKnotP * phi);
        float z = 0.15 * cos(uKnotQ * phi);
        vec3 p3 = vec3(x, y, z) * uScale;
        float x1 = p3.x * cy + p3.z * sy;
        float z1 = -p3.x * sy + p3.z * cy;
        float y2 = p3.y * cx - z1 * sx;
        float z2 = p3.y * sx + z1 * cx;
        p3 = vec3(x1, y2, z2);
        p3.z += 1.8;
        vec2 proj = p3.xy / p3.z;
        float d = length(uv - proj) - uTubeRadius;
        if(d < minDist) {
            minDist = d;
            depth = p3.z;
        }
    }
    float tubeGlow = smoothstep(0.02, 0.0, minDist) / (depth * depth);
    col = mix(vec3(0.0, 0.8, 1.0), vec3(0.6, 0.1, 0.9), sin(depth * 3.0) * 0.5 + 0.5) * tubeGlow;
    col += vec3(1.0) * smoothstep(0.005, 0.0, minDist) * (1.0 + midBoost * 2.0);
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

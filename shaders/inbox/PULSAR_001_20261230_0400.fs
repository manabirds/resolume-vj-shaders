/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A brilliant star core emits rotating light beams accompanied by concentric expanding energy shockwaves. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    float ringArg = r * uRingFreq - t * 4.0;
    float s = sin(ringArg);
    float rings = pow(max(s, 0.0), 8.0) * (1.0 + kick * 2.0);
    float rot = t * 0.5;
    float beam = pow(abs(cos((theta - rot) * uBeamCount)), uBeamTightness);
    float core = 0.05 / (r + 0.02) * (0.5 + kick * 1.5);
    vec3 col = vec3(0.1, 0.8, 1.0) * rings + vec3(0.9, 0.9, 1.0) * core + vec3(0.0, 0.4, 0.9) * beam * (0.5 + r);
    col = acesApprox(col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) * smoothstep(0.02, 0.08, luma) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

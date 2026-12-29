/*{ "ISFVSN": "2.0", "DESCRIPTION": "Sharp laser beams project from frame corners, intersecting in mid-air to form glowing geometric grids. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.015, "MIN": 0.005, "MAX": 0.04 }, { "NAME": "uSweepAmp", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uBeamWidth", "TYPE": "float", "DEFAULT": 0.005, "MIN": 0.001, "MAX": 0.02 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    for(int i=0; i<6; i++) {
        float angle = float(i) * 1.047197 + t * 0.2;
        vec2 dir = vec2(cos(angle), sin(angle));
        float dist = abs(dot(uv, vec2(-dir.y, dir.x)) + sin(t + float(i)) * uSweepAmp);
        float beam = uBeamWidth / (dist + 0.001);
        vec3 beamCol = vec3(0.1, 0.7, 1.0) * beam;
        col += beamCol * (1.0 + 2.0 * audioMod);
    }
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

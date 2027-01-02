/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Circular polariscope stress concentrations bloom outward around an outer annular plate bezel into tightly stacked rainbow isochromatic fringe rings while cyclical torsional loads expand and retract the outer lobes around a strictly black central mask.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "fringeFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 36.0 }, { "NAME": "centerGap", "TYPE": "float", "DEFAULT": 0.46, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "audioGain", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 2.0 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float bass = clamp(audioBass * audioGain, 0.0, 1.0);
    float high = clamp(audioHigh * audioGain, 0.0, 1.0);
    float effectiveGap = max(centerGap, 0.35);
    float safeMask = smoothstep(effectiveGap - 0.05, effectiveGap + 0.05, r);
    float stress = sin(r * fringeFreq - t * 2.0 + sin(th * 4.0) * 0.5) * (1.0 + bass);
    vec3 fringeCol = 0.5 + 0.5 * cos(6.2831853 * (stress * vec3(1.0, 1.15, 1.32) + vec3(0.0, 0.2, 0.4)));
    vec3 col = fringeCol * glow * (1.0 + high * 0.5);
    col = acesApprox(col);
    col *= safeMask;
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = smoothstep(0.02, 0.08, lum) * safeMask;
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "Stepped concentric Fresnel lighthouse lens rings feature sharp sawtooth prism refraction bands. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float t = mod(TIME * uSweepSpeed, 8.0) * 0.78539816;
    float ringVal = fract(r * uRingDensity - t);
    float sawtooth = abs(ringVal - 0.5) * 2.0;
    float edge = smoothstep(0.0, 0.08, sawtooth);
    vec3 col = vec3(
        0.2 + uDispersion * sin(r * 10.0 + t),
        0.7 + 0.3 * cos(ringVal * 3.14),
        0.95
    ) * (1.0 - edge);
    col = acesApprox(col);
    float alpha = layer3Alpha(col, 0.02, 0.08);
    gl_FragColor = vec4(col, alpha);
}

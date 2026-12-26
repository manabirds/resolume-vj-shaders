/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Stepped concentric Fresnel optical lighthouse lens rings refract light through sawtooth annular bands while preserving an immaculate central dark safe zone for Layer 3 overlays.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.42, "MIN": 0.35, "MAX": 0.72 }, { "NAME": "uRingDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 28.0 }, { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSweepSpeed", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [0.0, 0.9, 1.0, 1.0] } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float bass = shapeAudio(audioBass);
    float med = shapeAudio(audioMed);
    float high = shapeAudio(audioHigh);
    if (r < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    float ringPos = r * uRingDensity - t * uSweepSpeed + bass * 0.5;
    float saw = fract(ringPos);
    float edge = abs(dFdx(saw)) + abs(dFdy(saw));
    float rim = smoothstep(0.0, max(edge * 1.5, 0.02), saw) * smoothstep(1.0, 1.0 - max(edge * 1.5, 0.02), saw);
    float sweepAngle = theta + t * 0.5;
    float sweep = 0.5 + 0.5 * cos(sweepAngle * 3.0 + med * 3.14);
    vec3 col = primaryColor.rgb * rim * (1.0 + sweep * 1.5);
    col += vec3(high * uDispersion * 0.8, high * 0.4, 1.0 - high) * (1.0 - saw) * 0.5;
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = clamp(max(col.r, max(col.g, col.b)) * smoothstep(0.02, 0.08, lum), 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

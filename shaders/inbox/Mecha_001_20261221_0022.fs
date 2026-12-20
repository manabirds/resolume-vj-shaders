/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-detail Sci-Fi Mecha reactor core with interlocking gears", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "coreScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "gearDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 6.0, "MAX": 24.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "pulseAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= coreScale;
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    float r = length(uv);
    float a = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    float coreGlow = smoothstep(0.35, 0.0, r) * (1.0 + pulseAmount * sin(t * 4.0));
    col += vec3(0.0, 0.7, 1.0) * coreGlow * glowIntensity * 1.5;
    float gearAngle = a + t;
    float gearTeeth = 0.5 + 0.5 * cos(gearAngle * gearDensity);
    float gearRing = smoothstep(0.02, 0.0, abs(r - 0.4) - gearTeeth * 0.03);
    col += vec3(0.0, 1.0, 0.6) * gearRing * glowIntensity;
    float outerAngle = a - t * 0.7;
    float outerTeeth = 0.5 + 0.5 * sin(outerAngle * (gearDensity * 1.5));
    float outerRing = smoothstep(0.02, 0.0, abs(r - 0.6) - outerTeeth * 0.025);
    col += vec3(1.0, 0.4, 0.1) * outerRing * glowIntensity;
    float reticle = smoothstep(0.005, 0.0, abs(r - 0.75)) * step(0.7, abs(sin(a * 4.0)));
    col += vec3(0.9, 0.9, 1.0) * reticle * glowIntensity;
    col = smoothstep(0.02, 0.08, col);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}

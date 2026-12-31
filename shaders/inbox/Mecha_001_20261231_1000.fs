/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Counter-rotating armored turbine rings and precision-cut mechanical gears interlock around a blazing central energy core, catching razor-sharp metallic specular glints from an orbiting point light.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float r = length(uv);
    float th = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapeAudio(uAudioLow);
    
    float teeth = sin(th * 12.0 + t * 3.0) * 0.03;
    float gearRing = smoothstep(0.01, 0.0, abs(r - (0.4 + teeth)));
    float corePlasma = smoothstep(0.25, 0.0, r) * (1.0 + bass * 2.0);
    
    vec3 col = vec3(0.0);
    col += vec3(0.8, 0.9, 1.0) * gearRing * uGlow;
    col += vec3(0.1, 0.6, 1.0) * corePlasma;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}

/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "A morphing Gielis superformula blossom continuously mutates its angular petal count while radiating concentric glowing contour rings.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 6.0, "MIN": 3.0, "MAX": 12.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopProg = mod(TIME * uSpeed * 0.1, 1.0);
    float t = loopProg * 6.2831853;
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float a = 1.0, b = 1.0;
    float n1 = 0.3, n2 = 1.7, n3 = 1.7;
    float phi = uLobes * theta / 4.0;
    float rad = pow(pow(abs(cos(phi) / a), n2) + pow(abs(sin(phi) / b), n3), -1.0 / n1);
    
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float contour = abs(sin(r * uLayers * 3.14159 - t));
    float glow = smoothstep(0.1 + audioMod * 0.1, 0.0, contour) * smoothstep(1.2, 0.2, r);
    
    vec3 col = vec3(0.0, 0.8, 1.0) * glow * uGlow;
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}

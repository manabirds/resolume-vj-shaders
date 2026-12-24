/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Polar concentric circular waves and rotating grid Moire interference.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
precision mediump float;

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.3, 8.0) / 8.0 * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float r = length(uv);
    float audioBoost = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    
    float wave1 = sin((r - t * 0.2) * uDensity * 3.14159 + audioBoost);
    
    float c = tCircle.x;
    float s = tCircle.y;
    mat2 rot = mat2(c, -s, s, c);
    vec2 rotUV = rot * uv;
    float wave2 = sin((rotUV.x + uOffset) * uDensity * 3.14159);
    
    float moire = abs(wave1 * wave2);
    moire = pow(moire, uSharpness * 0.1);
    
    vec3 col = vec3(0.0, 1.0, 0.8) * moire * (1.0 + audioBoost);
    
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}

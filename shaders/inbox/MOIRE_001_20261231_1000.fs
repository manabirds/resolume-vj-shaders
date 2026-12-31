/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] High-contrast Moire beat fringes shimmer across pitch-black space where rotating linear laser gratings intersect expanding concentric wave fronts.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 }, { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 }, { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float audioMod = pow(clamp(uAudioFFT, 0.0, 1.0), 2.5);
    
    // Polar concentric waves
    float r = length(uv);
    float wave = sin(r * uDensity - t * 3.0 + audioMod * 3.0);
    
    // Rotating grating
    float ang = t * 0.2;
    mat2 rot = mat2(cos(ang), -sin(ang), sin(ang), cos(ang));
    vec2 uvRot = rot * uv;
    float grating = sin((uvRot.x + uOffset) * uDensity * 1.2);
    
    float moire = wave * grating;
    moire = exp(-abs(moire) * uSharpness);
    
    vec3 col = vec3(0.0, 0.85, 0.95) * moire * 1.5;
    col += vec3(0.9, 0.95, 1.0) * pow(moire, 3.0);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

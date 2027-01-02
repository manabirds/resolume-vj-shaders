/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A razor-edged pitch-black event horizon bends blazing accretion plasma into arched upper and lower Einstein halos over deep emptiness, swirling with Doppler-brightened orbital shear and delicate corona flares.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    if (r < uRadius) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float lensedTheta = theta + uSwirl / max(r, 0.05) - t;
    float discNoise = sin(lensedTheta * 8.0 + r * 15.0 - t * 3.0);
    float coronaIntensity = exp(-abs(r - uRadius) * uCorona) * (1.0 + audioMod * 2.0);
    
    vec3 col = vec3(0.0, 0.9, 1.0) * max(discNoise, 0.0) * (uRadius / r);
    col += vec3(1.0, 0.7, 0.2) * coronaIntensity;
    
    col = col / (1.0 + col);
    float lum = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode ? clamp(lum, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}

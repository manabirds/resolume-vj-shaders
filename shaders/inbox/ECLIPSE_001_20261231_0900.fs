/*{ "ISFVSN": "2.0", "DESCRIPTION": "A tilted incandescent accretion disk wraps gravitationally over an impenetrable pitch-black event horizon, flaring asymmetrically with Doppler-brightened corona wisps and crisp photon rims.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.785398;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    // Gravitational lensing swirl offset
    float swirlTheta = theta + uSwirl / max(r, 0.05) - t;
    vec2 polarMap = vec2(r, swirlTheta);
    
    // Accretion disk plasma filaments via trigonometric FBM
    float discNoise = sin(polarMap.x * 25.0 - polarMap.y * 3.0) * cos(polarMap.y * 4.0 + t);
    discNoise += 0.5 * sin(polarMap.x * 50.0 + t * 2.0);
    
    // Event Horizon mask
    float horizonMask = smoothstep(uRadius, uRadius + 0.02, r);
    
    // Corona exponential falloff with audio flare
    float audioKick = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float coronaFalloff = exp(-abs(r - uRadius) * (uCorona - audioKick * 4.0));
    
    vec3 col = vec3(0.0);
    if (r > uRadius) {
        vec3 plasmaCol = mix(vec3(0.0, 0.8, 1.0), vec3(1.0, 0.8, 0.2), sin(discNoise * 3.1415 + t) * 0.5 + 0.5);
        plasmaCol += vec3(1.0) * max(0.0, discNoise);
        col = plasmaCol * coronaFalloff * (2.0 + audioKick * 3.0);
    }
    
    // Black floor clipping
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    
    gl_FragColor = vec4(col, alpha);
}

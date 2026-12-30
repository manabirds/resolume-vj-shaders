/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Superheated plasma whips asymmetrically around a pitch-black event horizon, bending gravitationally overhead into luminous lensed arcs fringed with flickering coronal flares.",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "radius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "swirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "corona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "audioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
#ifdef GL_ES
precision mediump float;
#endif

float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * speed, 8.0) * 0.785398;
    float audioBoost = shapeAudio(audioLow);
    
    // Event Horizon mask
    float horizon = smoothstep(radius, radius + 0.02, r);
    
    // Accretion disk & Corona
    float warpedTheta = theta + swirl / max(r, 0.05) - t;
    float disk = sin(warpedTheta * 6.0) * 0.5 + 0.5;
    float cor = exp(-abs(r - radius) * (corona - audioBoost * 5.0));
    
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.6, 1.0) * disk * cor;
    col += vec3(1.0, 0.7, 0.2) * cor * 1.5;
    
    col *= horizon;
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
